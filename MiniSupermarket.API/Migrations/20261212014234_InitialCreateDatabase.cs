using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MiniSupermarket.API.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreateDatabase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    CategoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CategoryName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.CategoryId);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    ProductId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Barcode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ProductName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    StockQuantity = table.Column<int>(type: "int", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.ProductId);
                    table.CheckConstraint("CK_Products_Price_NonNegative", "[Price] >= 0");
                    table.CheckConstraint("CK_Products_StockQuantity_NonNegative", "[StockQuantity] >= 0");
                    table.ForeignKey(
                        name: "FK_Products_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "CategoryId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "CategoryId", "CategoryName", "Description" },
                values: new object[,]
                {
                    { 1, "Bút viết", "Bút bi, bút gel, bút máy, bút chì" },
                    { 2, "Vở và sổ", "Vở học sinh, sổ tay, sổ ghi chép" },
                    { 3, "Giấy văn phòng", "Giấy in, giấy photocopy, giấy màu" },
                    { 4, "Dụng cụ học tập", "Thước, compa, ê-ke, bảng con" },
                    { 5, "Dụng cụ văn phòng", "Kéo, dao rọc giấy, bấm kim, đục lỗ" },
                    { 6, "Bìa hồ sơ và file", "Bìa lá, bìa còng, file tài liệu" },
                    { 7, "Mực và vật tư máy in", "Mực in, hộp mực, linh kiện thay thế" },
                    { 8, "Thiết bị văn phòng", "Máy tính, máy tính để bàn, máy in" },
                    { 9, "Mỹ thuật và hội họa", "Màu vẽ, cọ, giấy vẽ, bút mỹ thuật" },
                    { 10, "Đồ thủ công", "Giấy thủ công, keo dán, vật liệu trang trí" },
                    { 11, "Ba lô và cặp sách", "Ba lô học sinh, cặp sách, túi đựng tài liệu" },
                    { 12, "Máy tính và phụ kiện", "Máy tính cầm tay, pin, phụ kiện điện tử" },
                    { 13, "Kẹp và lưu trữ tài liệu", "Kẹp giấy, ghim, hộp đựng tài liệu" },
                    { 14, "Bảng viết và phụ kiện", "Bảng trắng, bảng ghim, bút lông bảng" },
                    { 15, "Quà tặng và văn phòng phẩm khác", "Thiệp, giấy gói quà, vật phẩm theo mùa" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Categories_CategoryName",
                table: "Categories",
                column: "CategoryName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Products_Barcode",
                table: "Products",
                column: "Barcode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryId",
                table: "Products",
                column: "CategoryId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}
