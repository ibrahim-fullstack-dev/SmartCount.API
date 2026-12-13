using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmartCount.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddRoleDescriptionAndSoftDelete : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_AspNetRoles_tenant_id",
                table: "AspNetRoles");

            migrationBuilder.DropIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles");

            migrationBuilder.AddColumn<string>(
                name: "description",
                table: "AspNetRoles",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "is_deleted",
                table: "AspNetRoles",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoles_tenant_id_NormalizedName",
                table: "AspNetRoles",
                columns: new[] { "tenant_id", "NormalizedName" },
                unique: true,
                filter: "[tenant_id] IS NOT NULL AND [is_deleted] = 0");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true,
                filter: "[tenant_id] IS NULL AND [is_deleted] = 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Roles_DeletedMustBeInactive",
                table: "AspNetRoles",
                sql: "[is_deleted] = 0 OR [is_active] = 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_AspNetRoles_tenant_id_NormalizedName",
                table: "AspNetRoles");

            migrationBuilder.DropIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Roles_DeletedMustBeInactive",
                table: "AspNetRoles");

            migrationBuilder.DropColumn(
                name: "description",
                table: "AspNetRoles");

            migrationBuilder.DropColumn(
                name: "is_deleted",
                table: "AspNetRoles");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoles_tenant_id",
                table: "AspNetRoles",
                column: "tenant_id");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");
        }
    }
}
