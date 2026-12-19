using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MiniSupermarket.API.Migrations
{
    /// <inheritdoc />
    public partial class AlignSampleUsernames : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1,
                columns: new[] { "FullName", "Username" },
                values: new object[] { "Quản trị viên Sunny", "admin" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 2,
                columns: new[] { "FullName", "Role", "Username" },
                values: new object[] { "Thu ngân Sunny", "Cashier", "cashier" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 3,
                columns: new[] { "FullName", "Username" },
                values: new object[] { "Nguyễn Thị Mai", "cashier2" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1,
                columns: new[] { "FullName", "Username" },
                values: new object[] { "Nguyễn Quản Trị", "admin01" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 2,
                columns: new[] { "FullName", "Role", "Username" },
                values: new object[] { "Trần Giám Đốc", "Admin", "admin02" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 3,
                columns: new[] { "FullName", "Username" },
                values: new object[] { "Lê Thu Ngân", "cashier01" });
        }
    }
}
