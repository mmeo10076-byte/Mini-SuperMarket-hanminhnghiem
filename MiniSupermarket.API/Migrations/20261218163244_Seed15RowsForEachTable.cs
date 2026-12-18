using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MiniSupermarket.API.Migrations
{
    /// <inheritdoc />
    public partial class Seed15RowsForEachTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "CustomerId", "Address", "CustomerName", "MembershipRank", "PhoneNumber" },
                values: new object[] { 4, null, "Phạm Thị Dung", "Chuẩn", "0900000004" });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "CustomerId", "Address", "CustomerName", "MembershipRank", "PhoneNumber", "RewardPoints" },
                values: new object[,]
                {
                    { 5, null, "Hoàng Minh Đức", "Bạc", "0900000005", 35 },
                    { 6, null, "Võ Thị Lan", "Vàng", "0900000006", 180 },
                    { 7, null, "Đặng Quốc Hưng", "Chuẩn", "0900000007", 12 },
                    { 8, null, "Bùi Ngọc Hà", "Bạch Kim", "0900000008", 720 },
                    { 9, null, "Đỗ Thành Công", "Bạc", "0900000009", 68 },
                    { 10, null, "Ngô Thị Hạnh", "Chuẩn", "0900000010", 5 },
                    { 11, null, "Trương Gia Bảo", "Vàng", "0900000011", 240 }
                });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "CustomerId", "Address", "CustomerName", "MembershipRank", "PhoneNumber" },
                values: new object[] { 12, null, "Phan Thị Ngọc", "Chuẩn", "0900000012" });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "CustomerId", "Address", "CustomerName", "MembershipRank", "PhoneNumber", "RewardPoints" },
                values: new object[,]
                {
                    { 13, null, "Lý Minh Khang", "Bạc", "0900000013", 42 },
                    { 14, null, "Huỳnh Thị Yến", "Vàng", "0900000014", 315 },
                    { 15, null, "Dương Văn Phúc", "Chuẩn", "0900000015", 18 }
                });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "OrderId", "CashierUsername", "CreatedDate", "CustomerId", "FinalAmount", "OrderCode", "RewardPoints", "TotalItems" },
                values: new object[,]
                {
                    { 1, "cashier", new DateTime(2026, 12, 18, 8, 15, 0, 0, DateTimeKind.Unspecified), 1, 5000m, "SUN-20261218-001", 5, 1 },
                    { 2, "cashier", new DateTime(2026, 12, 18, 8, 30, 0, 0, DateTimeKind.Unspecified), 2, 12000m, "SUN-20261218-002", 12, 1 },
                    { 3, "cashier", new DateTime(2026, 12, 18, 8, 45, 0, 0, DateTimeKind.Unspecified), 3, 65000m, "SUN-20261218-003", 65, 1 }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ProductId", "Barcode", "CategoryId", "CostPrice", "ProductName", "SellingPrice", "StockQuantity", "Unit" },
                values: new object[,]
                {
                    { 1, "8938501234501", 1, 3000m, "Bút bi Thiên Long", 5000m, 120, "Cây" },
                    { 2, "8938501234502", 2, 9000m, "Vở kẻ ngang 200 trang", 12000m, 80, "Cuốn" },
                    { 3, "8938501234503", 3, 52000m, "Giấy in A4 500 tờ", 65000m, 40, "Ream" },
                    { 4, "8938501234504", 4, 5000m, "Thước kẻ 20 cm", 9000m, 60, "Cây" },
                    { 5, "8938501234505", 5, 16000m, "Kéo văn phòng", 25000m, 35, "Cái" },
                    { 6, "8938501234506", 6, 10000m, "Bìa còng A4", 15000m, 50, "Cái" },
                    { 7, "8938501234507", 7, 65000m, "Mực in Canon", 80000m, 20, "Hộp" },
                    { 8, "8938501234508", 8, 210000m, "Máy tính để bàn mini", 250000m, 8, "Cái" },
                    { 9, "8938501234509", 9, 28000m, "Bộ màu nước 12 màu", 35000m, 25, "Bộ" },
                    { 10, "8938501234510", 10, 8000m, "Keo dán khô", 12000m, 45, "Thỏi" },
                    { 11, "8938501234511", 11, 290000m, "Ba lô học sinh", 350000m, 12, "Cái" },
                    { 12, "8938501234512", 12, 36000m, "Máy tính cầm tay", 45000m, 30, "Cái" },
                    { 13, "8938501234513", 13, 3000m, "Kẹp giấy màu", 5000m, 100, "Hộp" },
                    { 14, "8938501234514", 14, 95000m, "Bảng trắng mini", 120000m, 15, "Cái" },
                    { 15, "8938501234515", 15, 10000m, "Thiệp chúc mừng", 18000m, 40, "Tấm" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "FullName", "IsActive", "PasswordHash", "Role", "Username" },
                values: new object[,]
                {
                    { 3, "Nguyễn Thị Mai", true, "AQAAAAIAAYagAAAAEF7I7YGJAcrQ3RLuyX/da+/A4M/aOYkvyKT+UjPOlzF5bTUKIgCC08uzEMj81e5c3w==", "Cashier", "cashier02" },
                    { 4, "Trần Văn Nam", true, "AQAAAAIAAYagAAAAEF7I7YGJAcrQ3RLuyX/da+/A4M/aOYkvyKT+UjPOlzF5bTUKIgCC08uzEMj81e5c3w==", "Cashier", "cashier03" },
                    { 5, "Lê Thị Hoa", true, "AQAAAAIAAYagAAAAEF7I7YGJAcrQ3RLuyX/da+/A4M/aOYkvyKT+UjPOlzF5bTUKIgCC08uzEMj81e5c3w==", "Cashier", "cashier04" },
                    { 6, "Phạm Minh Tuấn", true, "AQAAAAIAAYagAAAAEF7I7YGJAcrQ3RLuyX/da+/A4M/aOYkvyKT+UjPOlzF5bTUKIgCC08uzEMj81e5c3w==", "Cashier", "cashier05" },
                    { 7, "Hoàng Thu Trang", true, "AQAAAAIAAYagAAAAEF7I7YGJAcrQ3RLuyX/da+/A4M/aOYkvyKT+UjPOlzF5bTUKIgCC08uzEMj81e5c3w==", "Cashier", "cashier06" },
                    { 8, "Đỗ Quốc Bảo", true, "AQAAAAIAAYagAAAAEF7I7YGJAcrQ3RLuyX/da+/A4M/aOYkvyKT+UjPOlzF5bTUKIgCC08uzEMj81e5c3w==", "Cashier", "cashier07" },
                    { 9, "Vũ Ngọc Anh", true, "AQAAAAIAAYagAAAAEF7I7YGJAcrQ3RLuyX/da+/A4M/aOYkvyKT+UjPOlzF5bTUKIgCC08uzEMj81e5c3w==", "Cashier", "cashier08" },
                    { 10, "Bùi Đức Long", true, "AQAAAAIAAYagAAAAEF7I7YGJAcrQ3RLuyX/da+/A4M/aOYkvyKT+UjPOlzF5bTUKIgCC08uzEMj81e5c3w==", "Cashier", "cashier09" },
                    { 11, "Đặng Mỹ Linh", true, "AQAAAAIAAYagAAAAEF7I7YGJAcrQ3RLuyX/da+/A4M/aOYkvyKT+UjPOlzF5bTUKIgCC08uzEMj81e5c3w==", "Cashier", "cashier10" },
                    { 12, "Ngô Hoàng Phúc", true, "AQAAAAIAAYagAAAAEF7I7YGJAcrQ3RLuyX/da+/A4M/aOYkvyKT+UjPOlzF5bTUKIgCC08uzEMj81e5c3w==", "Cashier", "cashier11" },
                    { 13, "Phan Thảo Vy", true, "AQAAAAIAAYagAAAAEF7I7YGJAcrQ3RLuyX/da+/A4M/aOYkvyKT+UjPOlzF5bTUKIgCC08uzEMj81e5c3w==", "Cashier", "cashier12" },
                    { 14, "Hồ Gia Huy", true, "AQAAAAIAAYagAAAAEF7I7YGJAcrQ3RLuyX/da+/A4M/aOYkvyKT+UjPOlzF5bTUKIgCC08uzEMj81e5c3w==", "Cashier", "cashier13" },
                    { 15, "Dương Khánh An", true, "AQAAAAIAAYagAAAAEF7I7YGJAcrQ3RLuyX/da+/A4M/aOYkvyKT+UjPOlzF5bTUKIgCC08uzEMj81e5c3w==", "Cashier", "cashier14" }
                });

            migrationBuilder.InsertData(
                table: "OrderDetails",
                columns: new[] { "OrderDetailId", "LineTotal", "OrderId", "ProductId", "Quantity", "UnitPrice" },
                values: new object[,]
                {
                    { 1, 5000m, 1, 1, 1, 5000m },
                    { 2, 12000m, 2, 2, 1, 12000m },
                    { 3, 65000m, 3, 3, 1, 65000m }
                });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "OrderId", "CashierUsername", "CreatedDate", "CustomerId", "FinalAmount", "OrderCode", "RewardPoints", "TotalItems" },
                values: new object[,]
                {
                    { 4, "cashier", new DateTime(2026, 12, 18, 9, 0, 0, 0, DateTimeKind.Unspecified), 4, 9000m, "SUN-20261218-004", 9, 1 },
                    { 5, "cashier", new DateTime(2026, 12, 18, 9, 15, 0, 0, DateTimeKind.Unspecified), 5, 25000m, "SUN-20261218-005", 25, 1 },
                    { 6, "cashier", new DateTime(2026, 12, 18, 9, 30, 0, 0, DateTimeKind.Unspecified), 6, 15000m, "SUN-20261218-006", 15, 1 },
                    { 7, "cashier", new DateTime(2026, 12, 18, 9, 45, 0, 0, DateTimeKind.Unspecified), 7, 80000m, "SUN-20261218-007", 80, 1 },
                    { 8, "cashier", new DateTime(2026, 12, 18, 10, 0, 0, 0, DateTimeKind.Unspecified), 8, 250000m, "SUN-20261218-008", 250, 1 },
                    { 9, "cashier", new DateTime(2026, 12, 18, 10, 15, 0, 0, DateTimeKind.Unspecified), 9, 35000m, "SUN-20261218-009", 35, 1 },
                    { 10, "cashier", new DateTime(2026, 12, 18, 10, 30, 0, 0, DateTimeKind.Unspecified), 10, 12000m, "SUN-20261218-010", 12, 1 },
                    { 11, "cashier", new DateTime(2026, 12, 18, 10, 45, 0, 0, DateTimeKind.Unspecified), 11, 350000m, "SUN-20261218-011", 350, 1 },
                    { 12, "cashier", new DateTime(2026, 12, 18, 11, 0, 0, 0, DateTimeKind.Unspecified), 12, 45000m, "SUN-20261218-012", 45, 1 },
                    { 13, "cashier", new DateTime(2026, 12, 18, 11, 15, 0, 0, DateTimeKind.Unspecified), 13, 5000m, "SUN-20261218-013", 5, 1 },
                    { 14, "cashier", new DateTime(2026, 12, 18, 11, 30, 0, 0, DateTimeKind.Unspecified), 14, 120000m, "SUN-20261218-014", 120, 1 },
                    { 15, "cashier", new DateTime(2026, 12, 18, 11, 45, 0, 0, DateTimeKind.Unspecified), 15, 18000m, "SUN-20261218-015", 18, 1 }
                });

            migrationBuilder.InsertData(
                table: "OrderDetails",
                columns: new[] { "OrderDetailId", "LineTotal", "OrderId", "ProductId", "Quantity", "UnitPrice" },
                values: new object[,]
                {
                    { 4, 9000m, 4, 4, 1, 9000m },
                    { 5, 25000m, 5, 5, 1, 25000m },
                    { 6, 15000m, 6, 6, 1, 15000m },
                    { 7, 80000m, 7, 7, 1, 80000m },
                    { 8, 250000m, 8, 8, 1, 250000m },
                    { 9, 35000m, 9, 9, 1, 35000m },
                    { 10, 12000m, 10, 10, 1, 12000m },
                    { 11, 350000m, 11, 11, 1, 350000m },
                    { 12, 45000m, 12, 12, 1, 45000m },
                    { 13, 5000m, 13, 13, 1, 5000m },
                    { 14, 120000m, 14, 14, 1, 120000m },
                    { 15, 18000m, 15, 15, 1, 18000m }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 15);
        }
    }
}
