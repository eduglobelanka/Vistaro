using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Vistro.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class RedesignStudentProfileAvailability : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "StudentAvailabilities");

            migrationBuilder.DropColumn(
                name: "IsProfileCompleted",
                table: "StudentProfiles");

            migrationBuilder.AddColumn<decimal>(
                name: "ExpectedHourlyRate",
                table: "StudentProfiles",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PreferredJobCategories",
                table: "StudentProfiles",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PreferredSearchRadius",
                table: "StudentProfiles",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsAvailableForWork",
                table: "StudentProfiles",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ExpectedHourlyRate",
                table: "StudentProfiles");

            migrationBuilder.DropColumn(
                name: "PreferredJobCategories",
                table: "StudentProfiles");

            migrationBuilder.DropColumn(
                name: "PreferredSearchRadius",
                table: "StudentProfiles");

            migrationBuilder.DropColumn(
                name: "IsAvailableForWork",
                table: "StudentProfiles");

            migrationBuilder.AddColumn<bool>(
                name: "IsProfileCompleted",
                table: "StudentProfiles",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "StudentAvailabilities",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StudentProfileId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DayOfWeek = table.Column<int>(type: "int", nullable: false),
                    IsAvailable = table.Column<bool>(type: "bit", nullable: false),
                    TimeSlot = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentAvailabilities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StudentAvailabilities_StudentProfiles_StudentProfileId",
                        column: x => x.StudentProfileId,
                        principalTable: "StudentProfiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_StudentAvailabilities_StudentProfileId_DayOfWeek_TimeSlot",
                table: "StudentAvailabilities",
                columns: new[] { "StudentProfileId", "DayOfWeek", "TimeSlot" },
                unique: true);
        }
    }
}
