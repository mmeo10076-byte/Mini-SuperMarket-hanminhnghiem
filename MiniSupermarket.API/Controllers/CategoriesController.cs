using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CategoriesController : ControllerBase
    {
        private readonly SupermarketDbContext _context;

        public CategoriesController(SupermarketDbContext context) => _context = context;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Category>>> GetAll() =>
            Ok(await _context.Categories.AsNoTracking().ToListAsync());

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Category>> GetById(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            return category is null
                ? NotFound(new { message = "Không tìm thấy nhóm hàng trong cơ sở dữ liệu." })
                : Ok(category);
        }

        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<Category>>> Search([FromQuery] string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return BadRequest(new { message = "Vui lòng nhập từ khóa tìm kiếm." });

            var result = await _context.Categories
                .AsNoTracking()
                .Where(category => category.CategoryName.Contains(keyword))
                .ToListAsync();
            return Ok(result);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<Category>> Create([FromBody] Category newCategory)
        {
            var normalizedName = newCategory.CategoryName.Trim();
            if (await _context.Categories.AnyAsync(category => category.CategoryName == normalizedName))
                return Conflict(new { message = $"Tên nhóm hàng '{normalizedName}' đã tồn tại." });

            newCategory.CategoryName = normalizedName;
            newCategory.Description = newCategory.Description?.Trim();
            _context.Categories.Add(newCategory);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = newCategory.CategoryId }, newCategory);
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id, [FromBody] Category updateCategory)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category is null)
                return NotFound(new { message = "Không tìm thấy nhóm hàng cần cập nhật." });

            var normalizedName = updateCategory.CategoryName.Trim();
            if (await _context.Categories.AnyAsync(item => item.CategoryId != id && item.CategoryName == normalizedName))
                return Conflict(new { message = $"Tên nhóm hàng '{normalizedName}' đã tồn tại." });

            category.CategoryName = normalizedName;
            category.Description = updateCategory.Description?.Trim();
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category is null)
                return NotFound(new { message = "Không tìm thấy nhóm hàng cần xóa." });

            if (await _context.Products.AnyAsync(product => product.CategoryId == id))
                return Conflict(new { message = "Không thể xóa nhóm hàng đang có sản phẩm." });

            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpGet("admin-dashboard")]
        [Authorize(Roles = "Admin")]
        public IActionResult GetAdminDashboard() =>
            Ok(new { message = "Chào mừng Admin! Bạn có toàn quyền quản trị hệ thống siêu thị mini." });

        [HttpGet("staff-pos")]
        [Authorize(Roles = "Admin,Cashier")]
        public IActionResult GetStaffPos() =>
            Ok(new { message = "Màn hình POS Thu ngân sẵn sàng phục vụ bán hàng." });
    }
}
