using HrAiWorkflow.Agents;
using HrAiWorkflow.Infrastructure;
using HrAiWorkflow.Web.Hubs;
using HrAiWorkflow.Web.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.Extensions.AI;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using ModelContextProtocol.Client;
using OllamaSharp;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Persistence
builder.Services.AddPersistence(
    builder.Configuration.GetConnectionString("DefaultConnection")!);

// Chat client (Ollama via Microsoft.Extensions.AI)
builder.Services.AddSingleton<IChatClient>(sp =>
    ((IChatClient)new OllamaApiClient(
        new Uri(builder.Configuration["Ollama:Endpoint"]!),
        builder.Configuration["Ollama:Model"]!))
        .AsBuilder()
        .UseFunctionInvocation()
        .Build());

// MCP tools (fetched from McpServer on startup, cached in DI)
builder.Services.AddSingleton<IList<AITool>>(sp => new List<AITool>());

// OIDC Authentication
builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = OpenIdConnectDefaults.AuthenticationScheme;
})
.AddCookie(options =>
{
    options.Cookie.Name = "hr-ai-workflow";
    options.Cookie.SameSite = SameSiteMode.None;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
})
.AddOpenIdConnect(options =>
{
    options.Authority = builder.Configuration["Oidc:Authority"];
    options.ClientId = builder.Configuration["Oidc:ClientId"];
    options.ClientSecret = builder.Configuration["Oidc:ClientSecret"];
    options.ResponseType = OpenIdConnectResponseType.Code;
    options.SaveTokens = true;
    options.GetClaimsFromUserInfoEndpoint = true;
    options.Scope.Clear();
    options.Scope.Add("openid");
    options.Scope.Add("profile");
    options.Scope.Add("email");
    options.Scope.Add("roles");
    options.Scope.Add("hr-ai-workflow-api");
    options.TokenValidationParameters.NameClaimType = "name";
    options.TokenValidationParameters.RoleClaimType = "role";
    // Dev: accept self-signed cert on Duende
    options.BackchannelHttpHandler = new HttpClientHandler
    {
        ServerCertificateCustomValidationCallback =
            HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
    };
});

// Agents
builder.Services.AddScoped<HrDraftAgent>();
builder.Services.AddScoped<ComplianceAgent>();
builder.Services.AddScoped<AgentOrchestrator>();

builder.Services.AddAuthorization();
builder.Services.AddHttpContextAccessor();
builder.Services.AddCascadingAuthenticationState();

// SignalR + notifications
builder.Services.AddSignalR();
builder.Services.AddScoped<NotificationService>();

// Word export
builder.Services.AddScoped<WordExportService>();

var app = builder.Build();

// Fetch MCP tools from server (best-effort at startup)
try
{
    var transport = new HttpClientTransport(new HttpClientTransportOptions
    {
        Endpoint = new Uri(app.Configuration["McpServer:SseEndpoint"]!)
    });
    await using var mcpClient = await McpClient.CreateAsync(transport);
    var tools = await mcpClient.ListToolsAsync();
    var toolList = app.Services.GetRequiredService<IList<AITool>>();
    foreach (var tool in tools)
        toolList.Add(tool);
}
catch (Exception ex)
{
    var logger = app.Services.GetRequiredService<ILogger<Program>>();
    logger.LogWarning(ex, "Could not connect to MCP server at startup. Tools unavailable.");
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

app.UseAuthentication();
app.UseAuthorization();

// Login/logout endpoints
app.MapGet("/login", (string? returnUrl) =>
    TypedResults.Challenge(new Microsoft.AspNetCore.Authentication.AuthenticationProperties
    {
        RedirectUri = returnUrl ?? "/"
    }, [OpenIdConnectDefaults.AuthenticationScheme]));

app.MapGet("/logout", async (HttpContext ctx) =>
{
    await ctx.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    return TypedResults.Challenge(
        new Microsoft.AspNetCore.Authentication.AuthenticationProperties
        {
            RedirectUri = "/"
        }, [OpenIdConnectDefaults.AuthenticationScheme]);
});

app.MapHub<NotificationHub>("/hubs/notifications");

app.MapRazorComponents<HrAiWorkflow.Web.Components.App>()
    .AddInteractiveServerRenderMode();

app.Run();
