using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TicketSystem.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class Add_ManageUserPermission_Data : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Permissions",
                columns: ["Id", "PermissionCode", "ModuleName", "Description", "IsDeleted"],
                values: new object[,]
                {
                    { 9, "user:create", "User", "创建用户", false },
                    { 10, "user:update", "User", "更新用户信息", false }
                });

            migrationBuilder.InsertData(
                table: "RolePermissions",
                columns: ["RoleId", "PermissionId"],
                values: new object[,]
                {
                    { 1, 9 }, { 1, 10 }
                });

            // 强制重置 SQL Server 的自增种子，防止未来业务插入时发生主键冲突
            migrationBuilder.Sql("DBCC CHECKIDENT ('Permissions', RESEED, 10);");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(table: "RolePermissions", keyColumn: "PermissionId", keyValues: [9, 10]);
            migrationBuilder.DeleteData(table: "Permissions", keyColumn: "Id", keyValues: [9, 10]);
        }
    }
}
