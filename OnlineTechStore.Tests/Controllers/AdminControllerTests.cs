using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineTechStore.Controllers;
using OnlineTechStore.DTOs.Order;
using OnlineTechStore.DTOs.Product;
using OnlineTechStore.Models;
using OnlineTechStore.Services;
using System.Security.Claims;

namespace OnlineTechStore.Tests.Controllers
{
    public class AdminControllerTests
    {
        private AuthDbContext GetDbContext()
        {
            var options = new DbContextOptionsBuilder<AuthDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            return new AuthDbContext(options);
        }

        private UserManager<IdentityUser> GetUserManager(AuthDbContext context)
        {
            var store = new UserStore<IdentityUser>(context);
            return new UserManager<IdentityUser>(
                store,
                null,
                new PasswordHasher<IdentityUser>(),
                null,
                null,
                null,
                null,
                null,
                null);
        }

        [Fact]
        public async Task CreateProduct_ShouldReturnCreatedAndSaveProduct()
        {
            var context = GetDbContext();

            var productService = new ProductService(context);
            var logService = new AdminLogService(context);
            var orderService = new OrderService(context);
            var userManager = GetUserManager(context);

            var controller = new AdminController(
                productService,
                logService,
                orderService,
                userManager);

            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = new ClaimsPrincipal(new ClaimsIdentity(new Claim[]
                    {
                        new Claim(ClaimTypes.NameIdentifier, "admin1")
                    }))
                }
            };
            var dto = new CreateProductDto
            {
                Name = "Test Product",
                Description = "Test Description",
                Price = 100,
                Stock = 5,
                ImageUrl = "http://img.com"
            };
            var result = await controller.CreateProduct(dto);
            var createdResult = Assert.IsType<CreatedAtActionResult>(result);
            Assert.Equal(201, createdResult.StatusCode);
            Assert.Single(context.Products);
        }

        [Fact]
        public async Task DeactivateProduct_ShouldReturnNoContent()
        {
            var context = GetDbContext();
            var product = new Product
            {
                Name = "Phone",
                Description = "Test",
                Price = 100,
                Stock = 5,
                ImageUrl = "http://img.com",
                IsActive = true
            };
            context.Products.Add(product);
            await context.SaveChangesAsync();
            var productService = new ProductService(context);
            var logService = new AdminLogService(context);
            var orderService = new OrderService(context);
            var userManager = GetUserManager(context);

            var controller = new AdminController(
                productService,
                logService,
                orderService,
                userManager);

            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = new ClaimsPrincipal(new ClaimsIdentity(new Claim[]
                    {
                        new Claim(ClaimTypes.NameIdentifier, "admin1")
                    }))
                }
            };
            var result = await controller.DeactivateProduct(product.Id);
            Assert.IsType<NoContentResult>(result);
            var updated = await context.Products.FindAsync(product.Id);
            Assert.False(updated.IsActive);
        }

        [Fact]
        public async Task ChangeOrderStatus_ShouldReturnNoContent()
        {
            var context = GetDbContext();
            var order = new Order
            {
                UserId = "user1",
                Status = OrderStatus.Created,
                TotalPrice = 100
            };
            context.Orders.Add(order);
            await context.SaveChangesAsync();
            var productService = new ProductService(context);
            var logService = new AdminLogService(context);
            var orderService = new OrderService(context);
            var userManager = GetUserManager(context);

            var controller = new AdminController(
                productService,
                logService,
                orderService,
                userManager);

            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = new ClaimsPrincipal(new ClaimsIdentity(new Claim[]
                    {
                        new Claim(ClaimTypes.NameIdentifier, "admin1")
                    }))
                }
            };

            var dto = new ChangeOrderStatusDto
            {
                Status = OrderStatus.Paid
            };
            var result = await controller.ChangeOrderStatus(order.Id, dto);
            Assert.IsType<NoContentResult>(result);
            var updatedOrder = await context.Orders.FindAsync(order.Id);
            Assert.Equal(OrderStatus.Paid, updatedOrder.Status);
        }
    }
}
