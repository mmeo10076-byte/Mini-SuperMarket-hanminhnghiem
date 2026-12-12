using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin,Cashier")]
    public class CustomersController : ControllerBase
    {
        // Dữ liệu mẫu lưu tạm trên bộ nhớ (In-Memory)
        private static readonly List<Customer> _customers = new List<Customer>
        {
            new Customer { CustomerId = 1, CustomerName = "Nguyễn Văn An", PhoneNumber = "0901234567", Address = "Quận 1, TP.HCM", RewardPoints = 150, MembershipRank = "Bạc" },
            new Customer { CustomerId = 2, CustomerName = "Trần Thị Bình", PhoneNumber = "0912345678", Address = "Thủ Đức, TP.HCM", RewardPoints = 520, MembershipRank = "Vàng" },
            new Customer { CustomerId = 3, CustomerName = "Lê Hoàng Cường", PhoneNumber = "0987654321", Address = "Quận 7, TP.HCM", RewardPoints = 50, MembershipRank = "Chuẩn" },
            new Customer { CustomerId = 4, CustomerName = "Phạm Minh Dung", PhoneNumber = "0933445566", Address = "Bình Thạnh, TP.HCM", RewardPoints = 1200, MembershipRank = "Bạch Kim" }
        };

        // 1. GET: api/customers (Lấy toàn bộ danh sách)
        [HttpGet]
        public ActionResult<IEnumerable<Customer>> GetAll()
        {
            return Ok(_customers);
        }

        // 2. GET: api/customers/{id} (Lấy theo ID)
        [HttpGet("{id}")]
        public ActionResult<Customer> GetById(int id)
        {
            var customer = _customers.FirstOrDefault(c => c.CustomerId == id);
            if (customer == null) return NotFound($"Không tìm thấy khách hàng ID = {id}");
            return Ok(customer);
        }

        // 3. GET: api/customers/search?keyword=... (Tìm theo tên hoặc số điện thoại)
        [HttpGet("search")]
        public ActionResult<IEnumerable<Customer>> Search([FromQuery] string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword)) return Ok(_customers);

            var result = _customers.Where(c =>
                c.CustomerName.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                c.PhoneNumber.Contains(keyword, StringComparison.OrdinalIgnoreCase)
            ).ToList();

            return Ok(result);
        }

        // 4. POST: api/customers (Thêm khách hàng mới - kiểm tra trùng SĐT)
        [HttpPost]
        public ActionResult<Customer> Create([FromBody] Customer newCustomer)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            string normalizedPhone = newCustomer.PhoneNumber.Trim();
            bool isDuplicatePhone = _customers.Any(c =>
                c.PhoneNumber.Trim().Equals(normalizedPhone, StringComparison.OrdinalIgnoreCase));

            if (isDuplicatePhone)
            {
                return Conflict($"Số điện thoại '{normalizedPhone}' đã tồn tại trong hệ thống!");
            }

            int nextId = _customers.Any() ? _customers.Max(c => c.CustomerId) + 1 : 1;
            newCustomer.CustomerId = nextId;
            newCustomer.CustomerName = newCustomer.CustomerName.Trim();
            newCustomer.PhoneNumber = normalizedPhone;
            newCustomer.Address = newCustomer.Address?.Trim();
            if (string.IsNullOrWhiteSpace(newCustomer.MembershipRank))
                newCustomer.MembershipRank = "Chuẩn";

            _customers.Add(newCustomer);
            return CreatedAtAction(nameof(GetById), new { id = newCustomer.CustomerId }, newCustomer);
        }

        // 5. PUT: api/customers/{id} (Cập nhật thông tin - kiểm tra trùng SĐT với khách khác)
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Customer updatedCustomer)
        {
            var existing = _customers.FirstOrDefault(c => c.CustomerId == id);
            if (existing == null) return NotFound($"Không tìm thấy khách hàng ID = {id}");

            string normalizedPhone = updatedCustomer.PhoneNumber.Trim();
            bool isDuplicatePhone = _customers.Any(c =>
                c.CustomerId != id &&
                c.PhoneNumber.Trim().Equals(normalizedPhone, StringComparison.OrdinalIgnoreCase));

            if (isDuplicatePhone)
            {
                return Conflict($"Số điện thoại '{normalizedPhone}' đã được sử dụng bởi khách hàng khác!");
            }

            existing.CustomerName = updatedCustomer.CustomerName.Trim();
            existing.PhoneNumber = normalizedPhone;
            existing.Address = updatedCustomer.Address?.Trim();
            existing.RewardPoints = updatedCustomer.RewardPoints;
            existing.MembershipRank = updatedCustomer.MembershipRank;

            return NoContent();
        }

        // 6. DELETE: api/customers/{id} (Xóa khách hàng)
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id)
        {
            var existing = _customers.FirstOrDefault(c => c.CustomerId == id);
            if (existing == null) return NotFound($"Không tìm thấy khách hàng ID = {id}");

            _customers.Remove(existing);
            return NoContent();
        }
    }
}
