using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin,Cashier")]
    public class CustomersController : ControllerBase
    {
        private readonly SupermarketDbContext _context;

        public CustomersController(SupermarketDbContext context) => _context = context;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Customer>>> GetAll() =>
            Ok(await _context.Customers.AsNoTracking().ToListAsync());

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Customer>> GetById(int id)
        {
            var customer = await _context.Customers.FindAsync(id);
            return customer is null
                ? NotFound(new { message = $"Không tìm thấy khách hàng ID = {id}." })
                : Ok(customer);
        }

        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<Customer>>> Search([FromQuery] string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return BadRequest(new { message = "Vui lòng nhập tên hoặc số điện thoại cần tìm." });

            var result = await _context.Customers
                .AsNoTracking()
                .Where(customer => customer.CustomerName.Contains(keyword) || customer.PhoneNumber.Contains(keyword))
                .ToListAsync();
            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<Customer>> Create([FromBody] Customer newCustomer)
        {
            newCustomer.CustomerName = newCustomer.CustomerName.Trim();
            newCustomer.PhoneNumber = newCustomer.PhoneNumber.Trim();
            newCustomer.Address = newCustomer.Address?.Trim();
            newCustomer.MembershipRank = string.IsNullOrWhiteSpace(newCustomer.MembershipRank)
                ? "Chuẩn"
                : newCustomer.MembershipRank.Trim();

            if (await _context.Customers.AnyAsync(customer => customer.PhoneNumber == newCustomer.PhoneNumber))
                return Conflict(new { message = $"Số điện thoại '{newCustomer.PhoneNumber}' đã tồn tại." });

            _context.Customers.Add(newCustomer);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = newCustomer.CustomerId }, newCustomer);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] Customer updatedCustomer)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer is null)
                return NotFound(new { message = $"Không tìm thấy khách hàng ID = {id}." });

            var phone = updatedCustomer.PhoneNumber.Trim();
            if (await _context.Customers.AnyAsync(item => item.CustomerId != id && item.PhoneNumber == phone))
                return Conflict(new { message = $"Số điện thoại '{phone}' đã được sử dụng bởi khách hàng khác." });

            customer.CustomerName = updatedCustomer.CustomerName.Trim();
            customer.PhoneNumber = phone;
            customer.Address = updatedCustomer.Address?.Trim();
            customer.RewardPoints = updatedCustomer.RewardPoints;
            customer.MembershipRank = updatedCustomer.MembershipRank.Trim();
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer is null)
                return NotFound(new { message = $"Không tìm thấy khách hàng ID = {id}." });

            _context.Customers.Remove(customer);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}





