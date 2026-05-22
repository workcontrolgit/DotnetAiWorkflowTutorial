using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HrAiWorkflow.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ChatSessions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChatSessions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "HiringOrganizations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrganizationName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DepartmentName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AgencyDescription = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HiringOrganizations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ChatMessages",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SessionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Role = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChatMessages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ChatMessages_ChatSessions_SessionId",
                        column: x => x.SessionId,
                        principalTable: "ChatSessions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Positions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AnnouncementNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UsaJobsId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PositionUri = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ApplyUri = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Duties = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Qualifications = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Education = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Evaluations = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    KeyRequirements = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PromotionPotential = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsOpen = table.Column<bool>(type: "bit", nullable: false),
                    OccupationalSeries = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OccupationalSeriesTitle = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PayGradeMin = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PayGradeMax = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AppointmentType = table.Column<int>(type: "int", nullable: false),
                    PositionOfferingType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    WorkSchedule = table.Column<int>(type: "int", nullable: false),
                    OpenDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CloseDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    WhoMayApply = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HiringPath = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DutyLocation = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DutyLocationState = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TeleworkEligible = table.Column<bool>(type: "bit", nullable: false),
                    TravelRequired = table.Column<int>(type: "int", nullable: false),
                    SecurityClearance = table.Column<int>(type: "int", nullable: false),
                    ServiceType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SubAgencyName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TotalOpenings = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AdjudicationType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RemoteEligible = table.Column<bool>(type: "bit", nullable: false),
                    FinancialDisclosure = table.Column<bool>(type: "bit", nullable: false),
                    SupervisoryStatus = table.Column<bool>(type: "bit", nullable: false),
                    RelocationAuthorized = table.Column<bool>(type: "bit", nullable: false),
                    DrugTestRequired = table.Column<bool>(type: "bit", nullable: false),
                    PositionSensitivityAndRisk = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ContactName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ContactPhone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ContactEmail = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ContactAddress = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ConditionsOfEmployment = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RequiredDocuments = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HowToApply = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NextSteps = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AdditionalInformation = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    JobDescriptionFinal = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HiringOrganizationId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Positions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Positions_HiringOrganizations_HiringOrganizationId",
                        column: x => x.HiringOrganizationId,
                        principalTable: "HiringOrganizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "JobDescriptionDrafts",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PositionId = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CurrentContent = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IterationCount = table.Column<int>(type: "int", nullable: false),
                    CreatedByUserId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AssignedSpecialistId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_JobDescriptionDrafts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_JobDescriptionDrafts_Positions_PositionId",
                        column: x => x.PositionId,
                        principalTable: "Positions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PositionRemunerations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MinimumRange = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    MaximumRange = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    RateIntervalCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PositionId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PositionRemunerations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PositionRemunerations_Positions_PositionId",
                        column: x => x.PositionId,
                        principalTable: "Positions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ApprovalRecords",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DraftId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Action = table.Column<int>(type: "int", nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Timestamp = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ApprovalRecords", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ApprovalRecords_JobDescriptionDrafts_DraftId",
                        column: x => x.DraftId,
                        principalTable: "JobDescriptionDrafts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DraftIterations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DraftId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IterationNumber = table.Column<int>(type: "int", nullable: false),
                    HrDraftOutput = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ComplianceReport = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HumanFeedback = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RejectionRouting = table.Column<int>(type: "int", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DraftIterations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DraftIterations_JobDescriptionDrafts_DraftId",
                        column: x => x.DraftId,
                        principalTable: "JobDescriptionDrafts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ApprovalRecords_DraftId",
                table: "ApprovalRecords",
                column: "DraftId");

            migrationBuilder.CreateIndex(
                name: "IX_ChatMessages_SessionId",
                table: "ChatMessages",
                column: "SessionId");

            migrationBuilder.CreateIndex(
                name: "IX_DraftIterations_DraftId",
                table: "DraftIterations",
                column: "DraftId");

            migrationBuilder.CreateIndex(
                name: "IX_JobDescriptionDrafts_PositionId",
                table: "JobDescriptionDrafts",
                column: "PositionId");

            migrationBuilder.CreateIndex(
                name: "IX_PositionRemunerations_PositionId",
                table: "PositionRemunerations",
                column: "PositionId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Positions_HiringOrganizationId",
                table: "Positions",
                column: "HiringOrganizationId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ApprovalRecords");

            migrationBuilder.DropTable(
                name: "ChatMessages");

            migrationBuilder.DropTable(
                name: "DraftIterations");

            migrationBuilder.DropTable(
                name: "PositionRemunerations");

            migrationBuilder.DropTable(
                name: "ChatSessions");

            migrationBuilder.DropTable(
                name: "JobDescriptionDrafts");

            migrationBuilder.DropTable(
                name: "Positions");

            migrationBuilder.DropTable(
                name: "HiringOrganizations");
        }
    }
}
