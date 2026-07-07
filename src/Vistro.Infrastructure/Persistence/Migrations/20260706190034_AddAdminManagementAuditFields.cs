using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Vistro.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddAdminManagementAuditFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AdminComment",
                table: "ShopOwnerProfiles",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "BusinessDocuments",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AdminComment",
                table: "ShopOwnerProfiles");

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "BusinessDocuments");
        }
    }
}
