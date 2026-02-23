using Microsoft.AspNetCore.Http;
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
    public class CustomerControllerTests
    {
        private AuthDbContext GetDbContext()
        {
            var options = new DbContextOptionsBuilder<AuthDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            return new AuthDbContext(options);
        }

        [Fact]
        public async Task GetProducts_ShouldReturnOk()
        {
            var context = GetDbContext();
            context.Products.Add(new Product
            {
                Name = "Phone",
                Description = "Test",
                Price = 100,
                Stock = 10,
                ImageUrl = "http://test.com",
                IsActive = true
            });
            await context.SaveChangesAsync();
            var productService = new ProductService(context);
            var orderService = new OrderService(context);
            var controller = new CustomerController(productService, orderService);
            var result = await controller.GetProducts(new ProductQueryParameters());
            Assert.IsType<OkObjectResult>(result);
        }

        [Fact]
        public async Task GetProductById_ShouldReturnOk()
        {
            var context = GetDbContext();
            var product = new Product
            {
                Name = "Phone",
                Description = "Test",
                Price = 100,
                Stock = 10,
                ImageUrl = "http://test.com",
                IsActive = true
            };
            context.Products.Add(product);
            await context.SaveChangesAsync();
            var controller = new CustomerController(
                new ProductService(context),
                new OrderService(context));
            var result = await controller.GetProductById(product.Id);
            Assert.IsType<OkObjectResult>(result);
        }

        [Fact]
        public async Task CreateOrder_ShouldReturnCreated()
        {
            var context = GetDbContext();
            var product = new Product
            {
                Name = "Phone",
                Description = "Test",
                Price = 100,
                Stock = 10,
                ImageUrl = "http://test.com",
                IsActive = true
            };
            context.Products.Add(product);
            await context.SaveChangesAsync();
            var controller = new CustomerController(
                new ProductService(context),
                new OrderService(context));
            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = new ClaimsPrincipal(new ClaimsIdentity(new[]
                    {
                        new Claim(ClaimTypes.NameIdentifier, "user1")
                    }))
                }
            };
            var dto = new CreateOrderDto
            {
                Items = new List<CreateOrderItemDto>
                {
                    new CreateOrderItemDto
                    {
                        ProductId = product.Id,
                        Quantity = 1
                    }
                }
            };
            var result = await controller.CreateOrder(dto);
            Assert.IsType<CreatedAtActionResult>(result);
        }

        [Fact]
        public async Task CancelOrder_ShouldReturnNoContent()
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
            var controller = new CustomerController(
                new ProductService(context),
                new OrderService(context));
            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = new ClaimsPrincipal(new ClaimsIdentity(new[]
                    {
                        new Claim(ClaimTypes.NameIdentifier, "user1")
                    }))
                }
            };
            var result = await controller.CancelOrder(order.Id);
            Assert.IsType<NoContentResult>(result);
        }
    }
}
