using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TicketSystem.Infrastructure.Data.Migrations;

/// <inheritdoc />
public partial class Add_RoleRead_Permission : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.InsertData(
            table: "Permissions",
            columns: ["Id", "PermissionCode", "ModuleName", "Description", "IsDeleted"],
            values: [13, "role:read", "Role", "查看角色列表", false]);

        migrationBuilder.InsertData(
            table: "RolePermissions",
            columns: ["RoleId", "PermissionId"],
            values: [1, 13]);

        migrationBuilder.Sql("DBCC CHECKIDENT ('Permissions', RESEED, 13);");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(
            table: "RolePermissions",
            keyColumns: ["RoleId", "PermissionId"],
            keyValues: [1L, 13L]);

        migrationBuilder.DeleteData(
            table: "Permissions",
            keyColumn: "Id",
            keyValue: 13L);
    }
}
