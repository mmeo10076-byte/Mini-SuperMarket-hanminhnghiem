using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Data
{
    public class SupermarketDbContext : DbContext
    {
        public SupermarketDbContext(DbContextOptions<SupermarketDbContext> options) : base(options) { }

        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Product> Products => Set<Product>();
        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<User> Users => Set<User>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OrderDetail> OrderDetails => Set<OrderDetail>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Category>()
                .HasIndex(category => category.CategoryName)
                .IsUnique();

            modelBuilder.Entity<Product>()
                .HasIndex(product => product.Barcode)
                .IsUnique();

            modelBuilder.Entity<Product>()
                .HasOne(product => product.Category)
                .WithMany(category => category.Products)
                .HasForeignKey(product => product.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Product>().ToTable(table =>
            {
                table.HasCheckConstraint("CK_Products_CostPrice_NonNegative", "[CostPrice] >= 0");
                table.HasCheckConstraint("CK_Products_SellingPrice_NonNegative", "[SellingPrice] >= 0");
                table.HasCheckConstraint("CK_Products_StockQuantity_NonNegative", "[StockQuantity] >= 0");
            });
            modelBuilder.Entity<Product>().Property(product => product.Unit).HasDefaultValue("Cái");

            modelBuilder.Entity<User>().HasIndex(user => user.Username).IsUnique();
            modelBuilder.Entity<User>().Property(user => user.IsActive).HasDefaultValue(true);
            modelBuilder.Entity<Order>().HasIndex(order => order.OrderCode).IsUnique();
            modelBuilder.Entity<Order>().Property(order => order.CreatedDate).HasColumnType("datetime").HasDefaultValueSql("GETDATE()");
            modelBuilder.Entity<Order>().HasOne(order => order.Customer)
                .WithMany().HasForeignKey(order => order.CustomerId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<OrderDetail>().ToTable(table =>
                table.HasCheckConstraint("CK_OrderDetails_Quantity_Positive", "[Quantity] > 0"));
            modelBuilder.Entity<OrderDetail>().HasOne(detail => detail.Order)
                .WithMany(order => order.OrderDetails).HasForeignKey(detail => detail.OrderId)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<OrderDetail>().HasOne(detail => detail.Product)
                .WithMany(product => product.OrderDetails).HasForeignKey(detail => detail.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            // Tài khoản thực hành; mật khẩu mẫu được lưu bằng định dạng hash của ASP.NET Identity.
            const string samplePasswordHash = "AQAAAAIAAYagAAAAEF7I7YGJAcrQ3RLuyX/da+/A4M/aOYkvyKT+UjPOlzF5bTUKIgCC08uzEMj81e5c3w==";
            modelBuilder.Entity<User>().HasData(
                new User { UserId = 1, Username = "admin", PasswordHash = samplePasswordHash, FullName = "Quản trị viên Sunny", Role = "Admin", IsActive = true },
                new User { UserId = 2, Username = "cashier", PasswordHash = samplePasswordHash, FullName = "Thu ngân Sunny", Role = "Cashier", IsActive = true },
                new User { UserId = 3, Username = "cashier02", PasswordHash = samplePasswordHash, FullName = "Nguyễn Thị Mai", Role = "Cashier", IsActive = true },
                new User { UserId = 4, Username = "cashier03", PasswordHash = samplePasswordHash, FullName = "Trần Văn Nam", Role = "Cashier", IsActive = true },
                new User { UserId = 5, Username = "cashier04", PasswordHash = samplePasswordHash, FullName = "Lê Thị Hoa", Role = "Cashier", IsActive = true },
                new User { UserId = 6, Username = "cashier05", PasswordHash = samplePasswordHash, FullName = "Phạm Minh Tuấn", Role = "Cashier", IsActive = true },
                new User { UserId = 7, Username = "cashier06", PasswordHash = samplePasswordHash, FullName = "Hoàng Thu Trang", Role = "Cashier", IsActive = true },
                new User { UserId = 8, Username = "cashier07", PasswordHash = samplePasswordHash, FullName = "Đỗ Quốc Bảo", Role = "Cashier", IsActive = true },
                new User { UserId = 9, Username = "cashier08", PasswordHash = samplePasswordHash, FullName = "Vũ Ngọc Anh", Role = "Cashier", IsActive = true },
                new User { UserId = 10, Username = "cashier09", PasswordHash = samplePasswordHash, FullName = "Bùi Đức Long", Role = "Cashier", IsActive = true },
                new User { UserId = 11, Username = "cashier10", PasswordHash = samplePasswordHash, FullName = "Đặng Mỹ Linh", Role = "Cashier", IsActive = true },
                new User { UserId = 12, Username = "cashier11", PasswordHash = samplePasswordHash, FullName = "Ngô Hoàng Phúc", Role = "Cashier", IsActive = true },
                new User { UserId = 13, Username = "cashier12", PasswordHash = samplePasswordHash, FullName = "Phan Thảo Vy", Role = "Cashier", IsActive = true },
                new User { UserId = 14, Username = "cashier13", PasswordHash = samplePasswordHash, FullName = "Hồ Gia Huy", Role = "Cashier", IsActive = true },
                new User { UserId = 15, Username = "cashier14", PasswordHash = samplePasswordHash, FullName = "Dương Khánh An", Role = "Cashier", IsActive = true }
            );

            modelBuilder.Entity<Customer>()
                .HasIndex(customer => customer.PhoneNumber)
                .IsUnique();
            modelBuilder.Entity<Customer>().Property(customer => customer.RewardPoints).HasDefaultValue(0);
            modelBuilder.Entity<Customer>().Property(customer => customer.MembershipRank).HasDefaultValue("Chuẩn");

            modelBuilder.Entity<Category>().HasData(
                new Category { CategoryId = 1, CategoryName = "Bút viết", Description = "Bút bi, bút gel, bút máy, bút chì" },
                new Category { CategoryId = 2, CategoryName = "Vở và sổ", Description = "Vở học sinh, sổ tay, sổ ghi chép" },
                new Category { CategoryId = 3, CategoryName = "Giấy văn phòng", Description = "Giấy in, giấy photocopy, giấy màu" },
                new Category { CategoryId = 4, CategoryName = "Dụng cụ học tập", Description = "Thước, compa, ê-ke, bảng con" },
                new Category { CategoryId = 5, CategoryName = "Dụng cụ văn phòng", Description = "Kéo, dao rọc giấy, bấm kim, đục lỗ" },
                new Category { CategoryId = 6, CategoryName = "Bìa hồ sơ và file", Description = "Bìa lá, bìa còng, file tài liệu" },
                new Category { CategoryId = 7, CategoryName = "Mực và vật tư máy in", Description = "Mực in, hộp mực, linh kiện thay thế" },
                new Category { CategoryId = 8, CategoryName = "Thiết bị văn phòng", Description = "Máy tính, máy tính để bàn, máy in" },
                new Category { CategoryId = 9, CategoryName = "Mỹ thuật và hội họa", Description = "Màu vẽ, cọ, giấy vẽ, bút mỹ thuật" },
                new Category { CategoryId = 10, CategoryName = "Đồ thủ công", Description = "Giấy thủ công, keo dán, vật liệu trang trí" },
                new Category { CategoryId = 11, CategoryName = "Ba lô và cặp sách", Description = "Ba lô học sinh, cặp sách, túi đựng tài liệu" },
                new Category { CategoryId = 12, CategoryName = "Máy tính và phụ kiện", Description = "Máy tính cầm tay, pin, phụ kiện điện tử" },
                new Category { CategoryId = 13, CategoryName = "Kẹp và lưu trữ tài liệu", Description = "Kẹp giấy, ghim, hộp đựng tài liệu" },
                new Category { CategoryId = 14, CategoryName = "Bảng viết và phụ kiện", Description = "Bảng trắng, bảng ghim, bút lông bảng" },
                new Category { CategoryId = 15, CategoryName = "Quà tặng và văn phòng phẩm khác", Description = "Thiệp, giấy gói quà, vật phẩm theo mùa" }
            );

            modelBuilder.Entity<Customer>().HasData(
                new Customer { CustomerId = 1, CustomerName = "Nguyễn Văn A", PhoneNumber = "0901122334", MembershipRank = "Vàng", RewardPoints = 150 },
                new Customer { CustomerId = 2, CustomerName = "Trần Thị B", PhoneNumber = "0918877665", MembershipRank = "Bạc", RewardPoints = 50 },
                new Customer { CustomerId = 3, CustomerName = "Lê Văn C", PhoneNumber = "0983344556", MembershipRank = "Chuẩn", RewardPoints = 10 },
                new Customer { CustomerId = 4, CustomerName = "Phạm Thị Dung", PhoneNumber = "0900000004", MembershipRank = "Chuẩn", RewardPoints = 0 },
                new Customer { CustomerId = 5, CustomerName = "Hoàng Minh Đức", PhoneNumber = "0900000005", MembershipRank = "Bạc", RewardPoints = 35 },
                new Customer { CustomerId = 6, CustomerName = "Võ Thị Lan", PhoneNumber = "0900000006", MembershipRank = "Vàng", RewardPoints = 180 },
                new Customer { CustomerId = 7, CustomerName = "Đặng Quốc Hưng", PhoneNumber = "0900000007", MembershipRank = "Chuẩn", RewardPoints = 12 },
                new Customer { CustomerId = 8, CustomerName = "Bùi Ngọc Hà", PhoneNumber = "0900000008", MembershipRank = "Bạch Kim", RewardPoints = 720 },
                new Customer { CustomerId = 9, CustomerName = "Đỗ Thành Công", PhoneNumber = "0900000009", MembershipRank = "Bạc", RewardPoints = 68 },
                new Customer { CustomerId = 10, CustomerName = "Ngô Thị Hạnh", PhoneNumber = "0900000010", MembershipRank = "Chuẩn", RewardPoints = 5 },
                new Customer { CustomerId = 11, CustomerName = "Trương Gia Bảo", PhoneNumber = "0900000011", MembershipRank = "Vàng", RewardPoints = 240 },
                new Customer { CustomerId = 12, CustomerName = "Phan Thị Ngọc", PhoneNumber = "0900000012", MembershipRank = "Chuẩn", RewardPoints = 0 },
                new Customer { CustomerId = 13, CustomerName = "Lý Minh Khang", PhoneNumber = "0900000013", MembershipRank = "Bạc", RewardPoints = 42 },
                new Customer { CustomerId = 14, CustomerName = "Huỳnh Thị Yến", PhoneNumber = "0900000014", MembershipRank = "Vàng", RewardPoints = 315 },
                new Customer { CustomerId = 15, CustomerName = "Dương Văn Phúc", PhoneNumber = "0900000015", MembershipRank = "Chuẩn", RewardPoints = 18 }
            );

            modelBuilder.Entity<Product>().HasData(
                new Product { ProductId = 1, Barcode = "8938501234501", ProductName = "Bút bi Thiên Long", CostPrice = 3000m, SellingPrice = 5000m, StockQuantity = 120, Unit = "Cây", CategoryId = 1 },
                new Product { ProductId = 2, Barcode = "8938501234502", ProductName = "Vở kẻ ngang 200 trang", CostPrice = 9000m, SellingPrice = 12000m, StockQuantity = 80, Unit = "Cuốn", CategoryId = 2 },
                new Product { ProductId = 3, Barcode = "8938501234503", ProductName = "Giấy in A4 500 tờ", CostPrice = 52000m, SellingPrice = 65000m, StockQuantity = 40, Unit = "Ream", CategoryId = 3 },
                new Product { ProductId = 4, Barcode = "8938501234504", ProductName = "Thước kẻ 20 cm", CostPrice = 5000m, SellingPrice = 9000m, StockQuantity = 60, Unit = "Cây", CategoryId = 4 },
                new Product { ProductId = 5, Barcode = "8938501234505", ProductName = "Kéo văn phòng", CostPrice = 16000m, SellingPrice = 25000m, StockQuantity = 35, Unit = "Cái", CategoryId = 5 },
                new Product { ProductId = 6, Barcode = "8938501234506", ProductName = "Bìa còng A4", CostPrice = 10000m, SellingPrice = 15000m, StockQuantity = 50, Unit = "Cái", CategoryId = 6 },
                new Product { ProductId = 7, Barcode = "8938501234507", ProductName = "Mực in Canon", CostPrice = 65000m, SellingPrice = 80000m, StockQuantity = 20, Unit = "Hộp", CategoryId = 7 },
                new Product { ProductId = 8, Barcode = "8938501234508", ProductName = "Máy tính để bàn mini", CostPrice = 210000m, SellingPrice = 250000m, StockQuantity = 8, Unit = "Cái", CategoryId = 8 },
                new Product { ProductId = 9, Barcode = "8938501234509", ProductName = "Bộ màu nước 12 màu", CostPrice = 28000m, SellingPrice = 35000m, StockQuantity = 25, Unit = "Bộ", CategoryId = 9 },
                new Product { ProductId = 10, Barcode = "8938501234510", ProductName = "Keo dán khô", CostPrice = 8000m, SellingPrice = 12000m, StockQuantity = 45, Unit = "Thỏi", CategoryId = 10 },
                new Product { ProductId = 11, Barcode = "8938501234511", ProductName = "Ba lô học sinh", CostPrice = 290000m, SellingPrice = 350000m, StockQuantity = 12, Unit = "Cái", CategoryId = 11 },
                new Product { ProductId = 12, Barcode = "8938501234512", ProductName = "Máy tính cầm tay", CostPrice = 36000m, SellingPrice = 45000m, StockQuantity = 30, Unit = "Cái", CategoryId = 12 },
                new Product { ProductId = 13, Barcode = "8938501234513", ProductName = "Kẹp giấy màu", CostPrice = 3000m, SellingPrice = 5000m, StockQuantity = 100, Unit = "Hộp", CategoryId = 13 },
                new Product { ProductId = 14, Barcode = "8938501234514", ProductName = "Bảng trắng mini", CostPrice = 95000m, SellingPrice = 120000m, StockQuantity = 15, Unit = "Cái", CategoryId = 14 },
                new Product { ProductId = 15, Barcode = "8938501234515", ProductName = "Thiệp chúc mừng", CostPrice = 10000m, SellingPrice = 18000m, StockQuantity = 40, Unit = "Tấm", CategoryId = 15 }
            );

            modelBuilder.Entity<Order>().HasData(
                new Order { OrderId = 1, OrderCode = "SUN-20261218-001", CreatedDate = new DateTime(2026, 12, 18, 8, 15, 0), CashierUsername = "cashier", CustomerId = 1, TotalItems = 1, FinalAmount = 5000m, RewardPoints = 5 },
                new Order { OrderId = 2, OrderCode = "SUN-20261218-002", CreatedDate = new DateTime(2026, 12, 18, 8, 30, 0), CashierUsername = "cashier", CustomerId = 2, TotalItems = 1, FinalAmount = 12000m, RewardPoints = 12 },
                new Order { OrderId = 3, OrderCode = "SUN-20261218-003", CreatedDate = new DateTime(2026, 12, 18, 8, 45, 0), CashierUsername = "cashier", CustomerId = 3, TotalItems = 1, FinalAmount = 65000m, RewardPoints = 65 },
                new Order { OrderId = 4, OrderCode = "SUN-20261218-004", CreatedDate = new DateTime(2026, 12, 18, 9, 0, 0), CashierUsername = "cashier", CustomerId = 4, TotalItems = 1, FinalAmount = 9000m, RewardPoints = 9 },
                new Order { OrderId = 5, OrderCode = "SUN-20261218-005", CreatedDate = new DateTime(2026, 12, 18, 9, 15, 0), CashierUsername = "cashier", CustomerId = 5, TotalItems = 1, FinalAmount = 25000m, RewardPoints = 25 },
                new Order { OrderId = 6, OrderCode = "SUN-20261218-006", CreatedDate = new DateTime(2026, 12, 18, 9, 30, 0), CashierUsername = "cashier", CustomerId = 6, TotalItems = 1, FinalAmount = 15000m, RewardPoints = 15 },
                new Order { OrderId = 7, OrderCode = "SUN-20261218-007", CreatedDate = new DateTime(2026, 12, 18, 9, 45, 0), CashierUsername = "cashier", CustomerId = 7, TotalItems = 1, FinalAmount = 80000m, RewardPoints = 80 },
                new Order { OrderId = 8, OrderCode = "SUN-20261218-008", CreatedDate = new DateTime(2026, 12, 18, 10, 0, 0), CashierUsername = "cashier", CustomerId = 8, TotalItems = 1, FinalAmount = 250000m, RewardPoints = 250 },
                new Order { OrderId = 9, OrderCode = "SUN-20261218-009", CreatedDate = new DateTime(2026, 12, 18, 10, 15, 0), CashierUsername = "cashier", CustomerId = 9, TotalItems = 1, FinalAmount = 35000m, RewardPoints = 35 },
                new Order { OrderId = 10, OrderCode = "SUN-20261218-010", CreatedDate = new DateTime(2026, 12, 18, 10, 30, 0), CashierUsername = "cashier", CustomerId = 10, TotalItems = 1, FinalAmount = 12000m, RewardPoints = 12 },
                new Order { OrderId = 11, OrderCode = "SUN-20261218-011", CreatedDate = new DateTime(2026, 12, 18, 10, 45, 0), CashierUsername = "cashier", CustomerId = 11, TotalItems = 1, FinalAmount = 350000m, RewardPoints = 350 },
                new Order { OrderId = 12, OrderCode = "SUN-20261218-012", CreatedDate = new DateTime(2026, 12, 18, 11, 0, 0), CashierUsername = "cashier", CustomerId = 12, TotalItems = 1, FinalAmount = 45000m, RewardPoints = 45 },
                new Order { OrderId = 13, OrderCode = "SUN-20261218-013", CreatedDate = new DateTime(2026, 12, 18, 11, 15, 0), CashierUsername = "cashier", CustomerId = 13, TotalItems = 1, FinalAmount = 5000m, RewardPoints = 5 },
                new Order { OrderId = 14, OrderCode = "SUN-20261218-014", CreatedDate = new DateTime(2026, 12, 18, 11, 30, 0), CashierUsername = "cashier", CustomerId = 14, TotalItems = 1, FinalAmount = 120000m, RewardPoints = 120 },
                new Order { OrderId = 15, OrderCode = "SUN-20261218-015", CreatedDate = new DateTime(2026, 12, 18, 11, 45, 0), CashierUsername = "cashier", CustomerId = 15, TotalItems = 1, FinalAmount = 18000m, RewardPoints = 18 }
            );

            modelBuilder.Entity<OrderDetail>().HasData(
                new OrderDetail { OrderDetailId = 1, OrderId = 1, ProductId = 1, Quantity = 1, UnitPrice = 5000m, LineTotal = 5000m },
                new OrderDetail { OrderDetailId = 2, OrderId = 2, ProductId = 2, Quantity = 1, UnitPrice = 12000m, LineTotal = 12000m },
                new OrderDetail { OrderDetailId = 3, OrderId = 3, ProductId = 3, Quantity = 1, UnitPrice = 65000m, LineTotal = 65000m },
                new OrderDetail { OrderDetailId = 4, OrderId = 4, ProductId = 4, Quantity = 1, UnitPrice = 9000m, LineTotal = 9000m },
                new OrderDetail { OrderDetailId = 5, OrderId = 5, ProductId = 5, Quantity = 1, UnitPrice = 25000m, LineTotal = 25000m },
                new OrderDetail { OrderDetailId = 6, OrderId = 6, ProductId = 6, Quantity = 1, UnitPrice = 15000m, LineTotal = 15000m },
                new OrderDetail { OrderDetailId = 7, OrderId = 7, ProductId = 7, Quantity = 1, UnitPrice = 80000m, LineTotal = 80000m },
                new OrderDetail { OrderDetailId = 8, OrderId = 8, ProductId = 8, Quantity = 1, UnitPrice = 250000m, LineTotal = 250000m },
                new OrderDetail { OrderDetailId = 9, OrderId = 9, ProductId = 9, Quantity = 1, UnitPrice = 35000m, LineTotal = 35000m },
                new OrderDetail { OrderDetailId = 10, OrderId = 10, ProductId = 10, Quantity = 1, UnitPrice = 12000m, LineTotal = 12000m },
                new OrderDetail { OrderDetailId = 11, OrderId = 11, ProductId = 11, Quantity = 1, UnitPrice = 350000m, LineTotal = 350000m },
                new OrderDetail { OrderDetailId = 12, OrderId = 12, ProductId = 12, Quantity = 1, UnitPrice = 45000m, LineTotal = 45000m },
                new OrderDetail { OrderDetailId = 13, OrderId = 13, ProductId = 13, Quantity = 1, UnitPrice = 5000m, LineTotal = 5000m },
                new OrderDetail { OrderDetailId = 14, OrderId = 14, ProductId = 14, Quantity = 1, UnitPrice = 120000m, LineTotal = 120000m },
                new OrderDetail { OrderDetailId = 15, OrderId = 15, ProductId = 15, Quantity = 1, UnitPrice = 18000m, LineTotal = 18000m }
            );
        }
    }
}
