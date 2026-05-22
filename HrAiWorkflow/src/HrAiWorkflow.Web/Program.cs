var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();
app.UseStaticFiles();
app.UseAntiforgery();
app.MapRazorComponents<HrAiWorkflow.Web.Components.App>()
    .AddInteractiveServerRenderMode();
app.Run();
