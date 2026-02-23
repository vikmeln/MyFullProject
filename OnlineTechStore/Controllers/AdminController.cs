using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineTechStore.DTOs.Order;
using OnlineTechStore.DTOs.Product;
using OnlineTechStore.Services.Interface;

namespace OnlineTechStore.Controllers
{
    [Authorize(Roles = "Admin")]
    [ApiController]
    [Route("api/admin")]
    public class AdminController : ControllerBase
    {
        private readonly IProductService _productService;
        private readonly IAdminLogService _logService;
        private readonly IOrderService _orderService;
        private readonly UserManager<IdentityUser> _userManager;
        public AdminController(IProductService productService, IAdminLogService logService, IOrderService orderService, UserManager<IdentityUser> userManager)
        {
            _productService = productService;
            _logService = logService;
            _orderService = orderService;
            _userManager = userManager;
        }

        [HttpGet("users")]
        public async Task<IActionResult> GetUsers()
        {
            var adminId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            var users = await _userManager.Users
                .Select(u => new
                {
                    u.Id,
                    u.Email
                })
                .ToListAsync();
            await _logService.LogAsync(
                adminId,
                "ViewUsers",
                "User",
                0,
                "Просмотрен список пользователей"
            );
            return Ok(users);
        }

        [HttpPost("products")]
        public async Task<IActionResult> CreateProduct([FromBody] CreateProductDto dto)
        {
            var result = await _productService.CreateAsync(dto);
            var adminId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            await _logService.LogAsync(
                adminId,
                "CreateProduct",
                "Product",
                result.Id,
                $"Создан товар {result.Name}"
            );
            return CreatedAtAction(nameof(GetProductById), new { id = result.Id }, result);
        }

        [HttpPut("products/{id}")]
        public async Task<IActionResult> UpdateProduct(int id, [FromBody] UpdateProductDto dto)
        {
            var result = await _productService.UpdateAsync(id, dto);
            var adminId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            await _logService.LogAsync(
                adminId,
                "UpdateProduct",
                "Product",
                id,
                $"Обновлён товар {result.Name}"
            );
            return Ok(result);
        }

        [HttpDelete("products/{id}")]
        public async Task<IActionResult> DeactivateProduct(int id)
        {
            await _productService.DeactivateAsync(id);
            var adminId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            await _logService.LogAsync(
                adminId,
                "DeactivateProduct",
                "Product",
                id,
                $"Деактивирован товар с ID {id}"
            );
            return NoContent();
        }

        [HttpGet("products")]
        public async Task<IActionResult> GetAllProducts([FromQuery] ProductQueryParameters parameters)
        {
            var adminId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            var result = await _productService.GetAllPagedAsync(parameters);
            await _logService.LogAsync(
                adminId,
                "ViewProductsPaged",
                "Product",
                0,
                $"Просмотр страницы {parameters.Page} товаров"
            );
            return Ok(result);
        }

        [HttpGet("products/{id}")]
        public async Task<IActionResult> GetProductById(int id)
        {
            var product = await _productService.GetByIdForAdminAsync(id);
            return Ok(product);
        }

        [HttpPatch("orders/{id}/status")]
        public async Task<IActionResult> ChangeOrderStatus(int id, [FromBody] ChangeOrderStatusDto dto)
        {
            await _orderService.ChangeStatusAsync(id, dto.Status);
            var adminId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            await _logService.LogAsync(
                adminId,
                "ChangeOrderStatus",
                "Order",
                id,
                $"Изменён статус заказа на {dto.Status}"
            );
            return NoContent();
        }

        [HttpGet("orders/{id}")]
        public async Task<IActionResult> GetOrderById(int id)
        {
            var adminId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            var order = await _orderService.GetOrderByIdAsync(id, adminId, true);
            await _logService.LogAsync(
                adminId,
                "ViewOrder",
                "Order",
                id,
                $"Просмотрен заказ ID {id}"
            );
            return Ok(order);
        }

        [HttpGet("orders")]
        public async Task<IActionResult> GetAllOrders()
        {
            var adminId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            var orders = await _orderService.GetAllOrdersAsync();
            await _logService.LogAsync(
                adminId,
                "ViewAllOrders",
                "Order",
                0,
                "Просмотрен список всех заказов"
            );
            return Ok(orders);
        }
    }
}
