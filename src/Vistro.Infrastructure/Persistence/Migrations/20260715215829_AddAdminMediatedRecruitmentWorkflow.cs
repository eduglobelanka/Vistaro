using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Vistro.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddAdminMediatedRecruitmentWorkflow : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AdminComment",
                table: "JobApplications",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "AdminReviewStatus",
                table: "JobApplications",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<DateTime>(
                name: "AdminReviewedAt",
                table: "JobApplications",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ContactReleasedAt",
                table: "JobApplications",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ContactReleasedByAdminId",
                table: "JobApplications",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "EmployerReviewedAt",
                table: "JobApplications",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "EmployerStatus",
                table: "JobApplications",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<DateTime>(
                name: "InterviewRequestedAt",
                table: "JobApplications",
                type: "datetime2",
                nullable: true);

            migrationBuilder.Sql("""
                UPDATE [JobApplications]
                SET [Status] =
                    CASE [Status]
                        WHEN 2 THEN 7
                        WHEN 3 THEN 11
                        WHEN 4 THEN 13
                        WHEN 5 THEN 14
                        ELSE 1
                    END;

                UPDATE [JobApplications]
                SET
                    [AdminReviewStatus] =
                        CASE
                            WHEN [Status] IN (7, 11, 13) THEN 3
                            WHEN [Status] = 14 THEN 1
                            ELSE 1
                        END,
                    [EmployerStatus] =
                        CASE [Status]
                            WHEN 7 THEN 3
                            WHEN 11 THEN 7
                            WHEN 13 THEN 9
                            ELSE 1
                        END;
                """);

            migrationBuilder.CreateTable(
                name: "ContactReleases",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StudentProfileId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ShopOwnerProfileId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    JobApplicationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ApprovedByAdminId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    ReleasedFields = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    ApprovedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContactReleases", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ContactReleases_JobApplications_JobApplicationId",
                        column: x => x.JobApplicationId,
                        principalTable: "JobApplications",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ContactReleases_ShopOwnerProfiles_ShopOwnerProfileId",
                        column: x => x.ShopOwnerProfileId,
                        principalTable: "ShopOwnerProfiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ContactReleases_StudentProfiles_StudentProfileId",
                        column: x => x.StudentProfileId,
                        principalTable: "StudentProfiles",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ModeratedMessages",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SenderUserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    ReceiverUserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    JobApplicationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MessageText = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    ModerationStatus = table.Column<int>(type: "int", nullable: false),
                    ReviewedByAdminId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    ReviewedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RejectionReason = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsRead = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ModeratedMessages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ModeratedMessages_JobApplications_JobApplicationId",
                        column: x => x.JobApplicationId,
                        principalTable: "JobApplications",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_JobApplications_AdminReviewStatus",
                table: "JobApplications",
                column: "AdminReviewStatus");

            migrationBuilder.CreateIndex(
                name: "IX_JobApplications_EmployerStatus",
                table: "JobApplications",
                column: "EmployerStatus");

            migrationBuilder.CreateIndex(
                name: "IX_JobApplications_Status",
                table: "JobApplications",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_ContactReleases_JobApplicationId",
                table: "ContactReleases",
                column: "JobApplicationId");

            migrationBuilder.CreateIndex(
                name: "IX_ContactReleases_JobApplicationId_ShopOwnerProfileId",
                table: "ContactReleases",
                columns: new[] { "JobApplicationId", "ShopOwnerProfileId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ContactReleases_ShopOwnerProfileId",
                table: "ContactReleases",
                column: "ShopOwnerProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_ContactReleases_StudentProfileId",
                table: "ContactReleases",
                column: "StudentProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_ModeratedMessages_JobApplicationId",
                table: "ModeratedMessages",
                column: "JobApplicationId");

            migrationBuilder.CreateIndex(
                name: "IX_ModeratedMessages_ModerationStatus",
                table: "ModeratedMessages",
                column: "ModerationStatus");

            migrationBuilder.CreateIndex(
                name: "IX_ModeratedMessages_ReceiverUserId",
                table: "ModeratedMessages",
                column: "ReceiverUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ModeratedMessages_SenderUserId",
                table: "ModeratedMessages",
                column: "SenderUserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ContactReleases");

            migrationBuilder.DropTable(
                name: "ModeratedMessages");

            migrationBuilder.Sql("""
                UPDATE [JobApplications]
                SET [Status] =
                    CASE [Status]
                        WHEN 7 THEN 2
                        WHEN 11 THEN 3
                        WHEN 12 THEN 3
                        WHEN 13 THEN 4
                        WHEN 14 THEN 5
                        ELSE 1
                    END;
                """);

            migrationBuilder.DropIndex(
                name: "IX_JobApplications_AdminReviewStatus",
                table: "JobApplications");

            migrationBuilder.DropIndex(
                name: "IX_JobApplications_EmployerStatus",
                table: "JobApplications");

            migrationBuilder.DropIndex(
                name: "IX_JobApplications_Status",
                table: "JobApplications");

            migrationBuilder.DropColumn(
                name: "AdminComment",
                table: "JobApplications");

            migrationBuilder.DropColumn(
                name: "AdminReviewStatus",
                table: "JobApplications");

            migrationBuilder.DropColumn(
                name: "AdminReviewedAt",
                table: "JobApplications");

            migrationBuilder.DropColumn(
                name: "ContactReleasedAt",
                table: "JobApplications");

            migrationBuilder.DropColumn(
                name: "ContactReleasedByAdminId",
                table: "JobApplications");

            migrationBuilder.DropColumn(
                name: "EmployerReviewedAt",
                table: "JobApplications");

            migrationBuilder.DropColumn(
                name: "EmployerStatus",
                table: "JobApplications");

            migrationBuilder.DropColumn(
                name: "InterviewRequestedAt",
                table: "JobApplications");
        }
    }
}
