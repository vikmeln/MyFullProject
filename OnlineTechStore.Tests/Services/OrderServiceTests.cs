using Microsoft.EntityFrameworkCore;
using OnlineTechStore.DTOs.Order;
using OnlineTechStore.Exceptions;
using OnlineTechStore.Models;
using OnlineTechStore.Services;

namespace OnlineTechStore.Tests.Services
{
    public class OrderServiceTests
    {
        private AuthDbContext GetDbContext()
        {
            var options = new DbContextOptionsBuilder<AuthDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            return new AuthDbContext(options);
        }

        [Fact]
        public async Task CreateOrderAsync_ShouldCreateOrder_AndDecreaseStock()
        {
            var context = GetDbContext();
            var product = new Product
            {
                Name = "Test Product",
                Description = "Test",
                Price = 100,
                Stock = 10,
                ImageUrl = "http://test.com",
                IsActive = true
            };
            context.Products.Add(product);
            await context.SaveChangesAsync();
            var service = new OrderService(context);
            var dto = new CreateOrderDto
            {
                Items = new List<CreateOrderItemDto>
                {
                    new CreateOrderItemDto
                    {
                        ProductId = product.Id,
                        Quantity = 2
                    }
                }
            };
            var result = await service.CreateOrderAsync("user1", dto);
            Assert.NotNull(result);
            Assert.Equal(200, result.TotalPrice);
            Assert.Single(result.Items);
            var updatedProduct = await context.Products.FindAsync(product.Id);
            Assert.Equal(8, updatedProduct.Stock);
        }

        [Fact]
        public async Task CreateOrderAsync_ShouldThrowConflict_WhenOrderIsEmpty()
        {
            var context = GetDbContext();
            var service = new OrderService(context);
            var dto = new CreateOrderDto
            {
                Items = new List<CreateOrderItemDto>()
            };
            await Assert.ThrowsAsync<ConflictException>(() => service.CreateOrderAsync("user1", dto));
        }

        [Fact]
        public async Task CreateOrderAsync_ShouldThrowNotFound_WhenProductNotExists()
        {
            var context = GetDbContext();
            var service = new OrderService(context);
            var dto = new CreateOrderDto
            {
                Items = new List<CreateOrderItemDto>
                {
                    new CreateOrderItemDto
                    {
                        ProductId = 999,
                        Quantity = 1
                    }
                }
            };
            await Assert.ThrowsAsync<NotFoundException>(() => service.CreateOrderAsync("user1", dto));
        }

        [Fact]
        public async Task CreateOrderAsync_ShouldThrowConflict_WhenProductInactive()
        {
            var context = GetDbContext();
            context.Products.Add(new Product
            {
                Name = "Inactive",
                Description = "Test",
                Price = 100,
                Stock = 10,
                ImageUrl = "http://test.com",
                IsActive = false
            });
            await context.SaveChangesAsync();
            var service = new OrderService(context);
            var dto = new CreateOrderDto
            {
                Items = new List<CreateOrderItemDto>
                {
                    new CreateOrderItemDto
                    {
                        ProductId = 1,
                        Quantity = 1
                    }
                }
            };
            await Assert.ThrowsAsync<ConflictException>(() => service.CreateOrderAsync("user1", dto));
        }

        [Fact]
        public async Task CreateOrderAsync_ShouldThrowConflict_WhenNotEnoughStock()
        {
            var context = GetDbContext();
            context.Products.Add(new Product
            {
                Name = "LowStock",
                Description = "Test",
                Price = 100,
                Stock = 1,
                ImageUrl = "http://test.com",
                IsActive = true
            });
            await context.SaveChangesAsync();
            var service = new OrderService(context);
            var dto = new CreateOrderDto
            {
                Items = new List<CreateOrderItemDto>
                {
                    new CreateOrderItemDto
                    {
                        ProductId = 1,
                        Quantity = 5
                    }
                }
            };
            await Assert.ThrowsAsync<ConflictException>(() => service.CreateOrderAsync("user1", dto));
        }

        [Fact]
        public async Task ChangeStatusAsync_ShouldChangeStatusSuccessfully()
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
            var service = new OrderService(context);
            await service.ChangeStatusAsync(order.Id, OrderStatus.Paid);
            var updatedOrder = await context.Orders.FindAsync(order.Id);
            Assert.Equal(OrderStatus.Paid, updatedOrder.Status);
        }

        [Fact]
        public async Task ChangeStatusAsync_ShouldThrowNotFound_WhenOrderNotExists()
        {
            var context = GetDbContext();
            var service = new OrderService(context);
            await Assert.ThrowsAsync<NotFoundException>(() => service.ChangeStatusAsync(999, OrderStatus.Paid));
        }

        [Fact]
        public async Task ChangeStatusAsync_ShouldThrowConflict_WhenOrderIsFinal()
        {
            var context = GetDbContext();
            var order = new Order
            {
                UserId = "user1",
                Status = OrderStatus.Completed,
                TotalPrice = 100
            };
            context.Orders.Add(order);
            await context.SaveChangesAsync();
            var service = new OrderService(context);
            await Assert.ThrowsAsync<ConflictException>(() => service.ChangeStatusAsync(order.Id, OrderStatus.Paid));
        }

        [Fact]
        public async Task ChangeStatusAsync_ShouldThrowConflict_WhenInvalidTransition()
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
            var service = new OrderService(context);
            await Assert.ThrowsAsync<ConflictException>(() => service.ChangeStatusAsync(order.Id, OrderStatus.Completed));
        }

        [Fact]
        public async Task ChangeStatusAsync_ShouldReturnStock_WhenCancelled()
        {
            var context = GetDbContext();
            var product = new Product
            {
                Name = "Phone",
                Description = "Test",
                Price = 100,
                Stock = 5,
                ImageUrl = "http://test.com",
                IsActive = true
            };
            context.Products.Add(product);
            await context.SaveChangesAsync();
            var order = new Order
            {
                UserId = "user1",
                Status = OrderStatus.Created,
                TotalPrice = 100
            };
            context.Orders.Add(order);
            await context.SaveChangesAsync();
            context.OrderItems.Add(new OrderItem
            {
                OrderId = order.Id,
                ProductId = product.Id,
                Quantity = 2,
                PriceAtPurchase = 100
            });
            await context.SaveChangesAsync();
            var service = new OrderService(context);
            await service.ChangeStatusAsync(order.Id, OrderStatus.Cancelled);
            var updatedProduct = await context.Products.FindAsync(product.Id);
            Assert.Equal(7, updatedProduct.Stock);
        }

        [Fact]
        public async Task GetUserOrdersAsync_ShouldReturnOnlyUserOrders()
        {
            var context = GetDbContext();
            context.Orders.Add(new Order
            {
                UserId = "user1",
                Status = OrderStatus.Created,
                TotalPrice = 100
            });
            context.Orders.Add(new Order
            {
                UserId = "user2",
                Status = OrderStatus.Created,
                TotalPrice = 200
            });
            await context.SaveChangesAsync();
            var service = new OrderService(context);
            var result = await service.GetUserOrdersAsync("user1");
            Assert.Single(result);
            Assert.Equal(100, result.First().TotalPrice);
        }

        [Fact]
        public async Task GetUserOrdersAsync_ShouldReturnEmpty_WhenNoOrders()
        {
            var context = GetDbContext();
            var service = new OrderService(context);
            var result = await service.GetUserOrdersAsync("user1");
            Assert.Empty(result);
        }

        [Fact]
        public async Task GetUserOrdersAsync_ShouldIncludeOrderItems()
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
            context.OrderItems.Add(new OrderItem
            {
                OrderId = order.Id,
                ProductId = 1,
                Quantity = 2,
                PriceAtPurchase = 50
            });
            await context.SaveChangesAsync();
            var service = new OrderService(context);
            var result = await service.GetUserOrdersAsync("user1");
            Assert.Single(result);
            Assert.Single(result.First().Items);
        }

        [Fact]
        public async Task GetAllOrdersAsync_ShouldReturnAllOrders()
        {
            var context = GetDbContext();
            context.Orders.Add(new Order
            {
                UserId = "user1",
                Status = OrderStatus.Created,
                TotalPrice = 100
            });
            context.Orders.Add(new Order
            {
                UserId = "user2",
                Status = OrderStatus.Paid,
                TotalPrice = 200
            });
            await context.SaveChangesAsync();
            var service = new OrderService(context);
            var result = await service.GetAllOrdersAsync();
            Assert.Equal(2, result.Count);
        }

        [Fact]
        public async Task GetAllOrdersAsync_ShouldReturnEmpty_WhenNoOrders()
        {
            var context = GetDbContext();
            var service = new OrderService(context);
            var result = await service.GetAllOrdersAsync();
            Assert.Empty(result);
        }

        [Fact]
        public async Task GetAllOrdersAsync_ShouldIncludeOrderItems()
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
            context.OrderItems.Add(new OrderItem
            {
                OrderId = order.Id,
                ProductId = 1,
                Quantity = 2,
                PriceAtPurchase = 50
            });
            await context.SaveChangesAsync();
            var service = new OrderService(context);
            var result = await service.GetAllOrdersAsync();
            Assert.Single(result);
            Assert.Single(result.First().Items);
        }

        [Fact]
        public async Task GetOrderByIdAsync_ShouldReturnOrder_WhenUserOwnsOrder()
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
            var service = new OrderService(context);
            var result = await service.GetOrderByIdAsync(order.Id, "user1", false);
            Assert.Equal(order.Id, result.Id);
            Assert.Equal("Created", result.Status);
        }

        [Fact]
        public async Task GetOrderByIdAsync_ShouldReturnOrder_WhenAdmin()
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
            var service = new OrderService(context);
            var result = await service.GetOrderByIdAsync(order.Id, "adminUser", true);
            Assert.Equal(order.Id, result.Id);
        }

        [Fact]
        public async Task GetOrderByIdAsync_ShouldThrowNotFound_WhenOrderNotExists()
        {
            var context = GetDbContext();
            var service = new OrderService(context);
            await Assert.ThrowsAsync<NotFoundException>(() => service.GetOrderByIdAsync(999, "user1", false));
        }

        [Fact]
        public async Task GetOrderByIdAsync_ShouldThrowForbidden_WhenUserNotOwner()
        {
            var context = GetDbContext();
            var order = new Order
            {
                UserId = "ownerUser",
                Status = OrderStatus.Created,
                TotalPrice = 100
            };
            context.Orders.Add(order);
            await context.SaveChangesAsync();
            var service = new OrderService(context);
            await Assert.ThrowsAsync<ForbiddenException>(() => service.GetOrderByIdAsync(order.Id, "anotherUser", false));
        }

        [Fact]
        public async Task CancelOrderAsync_ShouldCancelOrder_AndRestoreStock()
        {
            var context = GetDbContext();
            var product = new Product
            {
                Name = "Phone",
                Description = "Test",
                Price = 100,
                Stock = 5,
                ImageUrl = "http://test.com",
                IsActive = true
            };
            context.Products.Add(product);
            await context.SaveChangesAsync();
            var order = new Order
            {
                UserId = "user1",
                Status = OrderStatus.Created,
                TotalPrice = 200,
                OrderItems = new List<OrderItem>
                {
                    new OrderItem
                    {
                        ProductId = product.Id,
                        Quantity = 2,
                        PriceAtPurchase = 100
                    }
                }
            };
            context.Orders.Add(order);
            await context.SaveChangesAsync();
            product.Stock -= 2;
            await context.SaveChangesAsync();
            var service = new OrderService(context);
            await service.CancelOrderAsync(order.Id, "user1");
            var updatedOrder = await context.Orders.FindAsync(order.Id);
            var updatedProduct = await context.Products.FindAsync(product.Id);
            Assert.Equal(OrderStatus.Cancelled, updatedOrder.Status);
            Assert.Equal(5, updatedProduct.Stock);
        }

        [Fact]
        public async Task CancelOrderAsync_ShouldThrowNotFound_WhenOrderNotExists()
        {
            var context = GetDbContext();
            var service = new OrderService(context);
            await Assert.ThrowsAsync<NotFoundException>(() => service.CancelOrderAsync(999, "user1"));
        }

        [Fact]
        public async Task CancelOrderAsync_ShouldThrowForbidden_WhenUserNotOwner()
        {
            var context = GetDbContext();
            var order = new Order
            {
                UserId = "owner",
                Status = OrderStatus.Created,
                TotalPrice = 100
            }; 
            context.Orders.Add(order);
            await context.SaveChangesAsync();
            var service = new OrderService(context);
            await Assert.ThrowsAsync<ForbiddenException>(() => service.CancelOrderAsync(order.Id, "anotherUser"));
        }

        [Fact]
        public async Task CancelOrderAsync_ShouldThrowConflict_WhenOrderShipped()
        {
            var context = GetDbContext();
            var order = new Order
            {
                UserId = "user1",
                Status = OrderStatus.Shipped,
                TotalPrice = 100
            };
            context.Orders.Add(order);
            await context.SaveChangesAsync();
            var service = new OrderService(context);
            await Assert.ThrowsAsync<ConflictException>(() => service.CancelOrderAsync(order.Id, "user1"));
        }

        [Fact]
        public async Task CancelOrderAsync_ShouldThrowConflict_WhenAlreadyCancelled()
        {
            var context = GetDbContext();
            var order = new Order
            {
                UserId = "user1",
                Status = OrderStatus.Cancelled,
                TotalPrice = 100
            };
            context.Orders.Add(order);
            await context.SaveChangesAsync();
            var service = new OrderService(context);
            await Assert.ThrowsAsync<ConflictException>(() => service.CancelOrderAsync(order.Id, "user1"));
        }
    }
}
