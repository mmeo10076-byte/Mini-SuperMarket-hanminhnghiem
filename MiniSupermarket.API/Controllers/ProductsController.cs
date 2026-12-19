using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public sealed class ProductsController : ControllerBase
{
    private readonly SupermarketDbContext _db;
    public ProductsController(SupermarketDbContext db) => _db = db;

    [HttpGet]
    [Authorize(Roles = "Admin,Warehouse")]
    public async Task<ActionResult<IEnumerable<ProductDto>>> GetAll([FromQuery] string? barcode = null, [FromQuery] int? categoryId = null)
    {
        IQueryable<Product> query = _db.Products.AsNoTracking().Include(product => product.Category);
        if (!string.IsNullOrWhiteSpace(barcode)) query = query.Where(product => product.Barcode.Contains(barcode.Trim()));
        if (categoryId.HasValue) query = query.Where(product => product.CategoryId == categoryId.Value);
        var products = await query.OrderBy(product => product.ProductId).ToListAsync();
        return Ok(products.Select(ToDto));
    }

    [HttpGet("barcode/{barcode}")]
    [Authorize(Roles = "Admin,Cashier,Warehouse")]
    public async Task<ActionResult<ProductDto>> GetByBarcode(string barcode)
    {
        var product = await _db.Products.AsNoTracking().Include(item => item.Category)
            .FirstOrDefaultAsync(item => item.Barcode == barcode.Trim());
        return product is null ? NotFound(new { message = "Không tìm thấy sản phẩm theo mã vạch." }) : Ok(ToDto(product));
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Warehouse")]
    public async Task<ActionResult<ProductDto>> Create(ProductRequest request)
    {
        var error = await ValidateRequest(request);
        if (error is not null) return BadRequest(new { message = error });
        var barcode = request.Barcode.Trim();
        if (await _db.Products.AnyAsync(product => product.Barcode == barcode)) return Conflict(new { message = "Mã vạch đã tồn tại." });
        var product = new Product
        {
            Barcode = barcode, ProductName = request.ProductName.Trim(), CostPrice = request.CostPrice,
            SellingPrice = request.SellingPrice, StockQuantity = request.StockQuantity,
            Unit = string.IsNullOrWhiteSpace(request.Unit) ? "Cái" : request.Unit.Trim(), CategoryId = request.CategoryId
        };
        _db.Products.Add(product);
        await _db.SaveChangesAsync();
        await _db.Entry(product).Reference(item => item.Category).LoadAsync();
        var result = ToDto(product);
        return Created($"/api/products/{product.ProductId}", result);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin,Warehouse")]
    public async Task<IActionResult> Update(int id, ProductRequest request)
    {
        var error = await ValidateRequest(request);
        if (error is not null) return BadRequest(new { message = error });
        var product = await _db.Products.Include(item => item.Category).FirstOrDefaultAsync(item => item.ProductId == id);
        if (product is null) return NotFound(new { message = "Không tìm thấy sản phẩm." });
        var barcode = request.Barcode.Trim();
        if (await _db.Products.AnyAsync(item => item.ProductId != id && item.Barcode == barcode)) return Conflict(new { message = "Mã vạch đã được sản phẩm khác sử dụng." });
        product.Barcode = barcode; product.ProductName = request.ProductName.Trim();
        product.CostPrice = request.CostPrice; product.SellingPrice = request.SellingPrice;
        product.StockQuantity = request.StockQuantity; product.Unit = string.IsNullOrWhiteSpace(request.Unit) ? "Cái" : request.Unit.Trim();
        product.CategoryId = request.CategoryId;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin,Warehouse")]
    public async Task<IActionResult> Delete(int id)
    {
        var product = await _db.Products.FindAsync(id);
        if (product is null) return NotFound();
        if (await _db.OrderDetails.AnyAsync(detail => detail.ProductId == id))
            return Conflict(new { message = "Không thể xóa sản phẩm đã xuất hiện trong hóa đơn." });
        _db.Products.Remove(product);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    private async Task<string?> ValidateRequest(ProductRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Barcode)) return "Mã vạch không được để trống.";
        if (string.IsNullOrWhiteSpace(request.ProductName)) return "Tên sản phẩm không được để trống.";
        if (request.CostPrice < 0 || request.SellingPrice < 0 || request.StockQuantity < 0) return "Giá và tồn kho không được âm.";
        if (!await _db.Categories.AnyAsync(category => category.CategoryId == request.CategoryId)) return "Nhóm hàng không tồn tại.";
        return null;
    }

    private static ProductDto ToDto(Product product) => new(product.ProductId, product.Barcode, product.ProductName,
        product.CostPrice, product.SellingPrice, product.StockQuantity, product.Unit, product.CategoryId, product.Category?.CategoryName ?? string.Empty);

    public sealed record ProductDto(int ProductId, string Barcode, string ProductName, decimal CostPrice,
        decimal SellingPrice, int StockQuantity, string Unit, int CategoryId, string CategoryName);
    public sealed class ProductRequest
    {
        public string Barcode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public decimal CostPrice { get; set; }
        public decimal SellingPrice { get; set; }
        public int StockQuantity { get; set; }
        public string Unit { get; set; } = "Cái";
        public int CategoryId { get; set; }
    }
}
