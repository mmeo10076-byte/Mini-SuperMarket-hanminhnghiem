using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MiniSupermarket.API.Migrations
{
    /// <inheritdoc />
    public partial class Buoi4RoleAccounts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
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

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 4,
                columns: new[] { "FullName", "Username" },
                values: new object[] { "Phạm Bán Hàng", "cashier02" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 5,
                columns: new[] { "FullName", "Username" },
                values: new object[] { "Hoàng Thu Ngân", "cashier03" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 6,
                columns: new[] { "FullName", "Username" },
                values: new object[] { "Vũ Thị Quầy", "cashier04" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 7,
                columns: new[] { "FullName", "Username" },
                values: new object[] { "Đỗ Bán Lẻ", "cashier05" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 8,
                columns: new[] { "FullName", "Role", "Username" },
                values: new object[] { "Ngô Quản Kho", "Warehouse", "ware01" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 9,
                columns: new[] { "FullName", "Role", "Username" },
                values: new object[] { "Bùi Kiểm Kê", "Warehouse", "ware02" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 10,
                columns: new[] { "FullName", "Role", "Username" },
                values: new object[] { "Dương Thủ Kho", "Warehouse", "ware03" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 11,
                columns: new[] { "FullName", "Role", "Username" },
                values: new object[] { "Lý Nhập Hàng", "Warehouse", "ware04" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 12,
                columns: new[] { "FullName", "Role", "Username" },
                values: new object[] { "Đặng Hỗ Trợ", "Admin", "admin_backup" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 13,
                columns: new[] { "FullName", "Username" },
                values: new object[] { "Hồ Ca Chiều", "cashier06" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 14,
                columns: new[] { "FullName", "Role", "Username" },
                values: new object[] { "Trương Vận Chuyển", "Warehouse", "ware05" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 15,
                columns: new[] { "FullName", "Role", "Username" },
                values: new object[] { "Mai Giám Sát", "Admin", "supervisor" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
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
                values: new object[] { "Nguyễn Thị Mai", "cashier02" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 4,
                columns: new[] { "FullName", "Username" },
                values: new object[] { "Trần Văn Nam", "cashier03" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 5,
                columns: new[] { "FullName", "Username" },
                values: new object[] { "Lê Thị Hoa", "cashier04" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 6,
                columns: new[] { "FullName", "Username" },
                values: new object[] { "Phạm Minh Tuấn", "cashier05" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 7,
                columns: new[] { "FullName", "Username" },
                values: new object[] { "Hoàng Thu Trang", "cashier06" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 8,
                columns: new[] { "FullName", "Role", "Username" },
                values: new object[] { "Đỗ Quốc Bảo", "Cashier", "cashier07" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 9,
                columns: new[] { "FullName", "Role", "Username" },
                values: new object[] { "Vũ Ngọc Anh", "Cashier", "cashier08" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 10,
                columns: new[] { "FullName", "Role", "Username" },
                values: new object[] { "Bùi Đức Long", "Cashier", "cashier09" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 11,
                columns: new[] { "FullName", "Role", "Username" },
                values: new object[] { "Đặng Mỹ Linh", "Cashier", "cashier10" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 12,
                columns: new[] { "FullName", "Role", "Username" },
                values: new object[] { "Ngô Hoàng Phúc", "Cashier", "cashier11" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 13,
                columns: new[] { "FullName", "Username" },
                values: new object[] { "Phan Thảo Vy", "cashier12" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 14,
                columns: new[] { "FullName", "Role", "Username" },
                values: new object[] { "Hồ Gia Huy", "Cashier", "cashier13" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 15,
                columns: new[] { "FullName", "Role", "Username" },
                values: new object[] { "Dương Khánh An", "Cashier", "cashier14" });
        }
    }
}
