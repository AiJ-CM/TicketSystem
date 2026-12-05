using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TicketSystem.Infrastructure.Data.Migrations;

/// <inheritdoc />
public partial class Add_TicketResolve_Permission : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.InsertData(
            table: "Permissions",
            columns: ["Id", "PermissionCode", "ModuleName", "Description", "IsDeleted"],
            values: [11, "ticket:resolve", "Ticket", "解决工单", false]);

        migrationBuilder.InsertData(
            table: "RolePermissions",
            columns: ["RoleId", "PermissionId"],
            values: new object[,]
            {
                { 1, 11 },
                { 2, 11 },
                { 3, 11 }
            });

        migrationBuilder.UpdateData(
            table: "Permissions",
            keyColumn: "Id",
            keyValue: 3,
            column: "Description",
            value: "更新工单状态");

        migrationBuilder.Sql("DBCC CHECKIDENT ('Permissions', RESEED, 11);");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(
            table: "RolePermissions",
            keyColumn: "PermissionId",
            keyValue: 11);

        migrationBuilder.DeleteData(
            table: "Permissions",
            keyColumn: "Id",
            keyValue: 11);

        migrationBuilder.UpdateData(
            table: "Permissions",
            keyColumn: "Id",
            keyValue: 3,
            column: "Description",
            value: "更新工单状态及提交解决方案");
    }
}
