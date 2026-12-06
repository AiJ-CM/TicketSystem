using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TicketSystem.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class Add_UserRead_Permission : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Permissions",
                columns: ["Id", "PermissionCode", "ModuleName", "Description", "IsDeleted"],
                values: [12, "user:read", "User", "查看用户列表", false]);

            migrationBuilder.InsertData(
                table: "RolePermissions",
                columns: ["RoleId", "PermissionId"],
                values: [1, 12]);

            migrationBuilder.Sql("DBCC CHECKIDENT ('Permissions', RESEED, 12);");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RolePermissions",
                keyColumns: ["RoleId", "PermissionId"],
                keyValues: [1L, 12L]);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 12L);
        }
    }
}
