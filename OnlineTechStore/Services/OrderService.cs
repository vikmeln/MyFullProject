using Microsoft.EntityFrameworkCore;
using OnlineTechStore.DTOs.Order;
using OnlineTechStore.Exceptions;
using OnlineTechStore.Models;
using OnlineTechStore.Services.Interface;

namespace OnlineTechStore.Services
{
    public class OrderService : IOrderService
    {
        private readonly AuthDbContext _context;
        public OrderService(AuthDbContext context)
        {
            _context = context;
        }

        public async Task<OrderResponseDto> CreateOrderAsync(string userId, CreateOrderDto dto)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            if (dto.Items == null || !dto.Items.Any())
                throw new ConflictException("Заказ не может быть пустым");
            var order = new Order
            {
                UserId = userId,
                Status = OrderStatus.Created,
                CreatedAt = DateTime.UtcNow,
                TotalPrice = 0
            };
            _context.Orders.Add(order);
            foreach (var item in dto.Items)
            {
                var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == item.ProductId);
                if (product == null)
                    throw new NotFoundException($"Товар с ID {item.ProductId} не найден");
                if (!product.IsActive)
                    throw new ConflictException($"Товар {product.Name} недоступен");
                if (product.Stock < item.Quantity)
                    throw new ConflictException($"Недостаточно товара {product.Name} на складе");
                product.Stock -= item.Quantity;
                var orderItem = new OrderItem
                {
                    Order = order,
                    ProductId = product.Id,
                    Quantity = item.Quantity,
                    PriceAtPurchase = product.Price
                };
                _context.OrderItems.Add(orderItem);
                order.TotalPrice += product.Price * item.Quantity;
            }
            await _context.SaveChangesAsync();
            var savedOrder = await _context.Orders.Include(o => o.OrderItems).FirstOrDefaultAsync(o => o.Id == order.Id);
            if (savedOrder == null)
                throw new Exception("Ошибка сохранения заказа");
            await transaction.CommitAsync();
            return new OrderResponseDto
            {
                Id = savedOrder.Id,
                Status = savedOrder.Status.ToString(),
                TotalPrice = savedOrder.TotalPrice,
                CreatedAt = savedOrder.CreatedAt,
                Items = savedOrder.OrderItems.Select(i => new OrderItemResponseDto
                {
                    ProductId = i.ProductId,
                    Quantity = i.Quantity,
                    PriceAtPurchase = i.PriceAtPurchase
                }).ToList()
            };
        }

        public async Task<List<OrderResponseDto>> GetUserOrdersAsync(string userId)
        {
            var orders = await _context.Orders
                .Where(o => o.UserId == userId)
                .Include(o => o.OrderItems)
                .ToListAsync();
            return orders.Select(order => new OrderResponseDto
            {
                Id = order.Id,
                Status = order.Status.ToString(),
                TotalPrice = order.TotalPrice,
                CreatedAt = order.CreatedAt,
                Items = order.OrderItems.Select(i => new OrderItemResponseDto
                {
                    ProductId = i.ProductId,
                    Quantity = i.Quantity,
                    PriceAtPurchase = i.PriceAtPurchase
                }).ToList()
            }).ToList();
        }

        public async Task<List<OrderResponseDto>> GetAllOrdersAsync()
        {
            var orders = await _context.Orders
                .Include(o => o.OrderItems)
                .ToListAsync();
            return orders.Select(order => new OrderResponseDto
            {
                Id = order.Id,
                Status = order.Status.ToString(),
                TotalPrice = order.TotalPrice,
                CreatedAt = order.CreatedAt,
                Items = order.OrderItems.Select(i => new OrderItemResponseDto
                {
                    ProductId = i.ProductId,
                    Quantity = i.Quantity,
                    PriceAtPurchase = i.PriceAtPurchase
                }).ToList()
            }).ToList();
        }

        public async Task<OrderResponseDto> GetOrderByIdAsync(int orderId, string userId, bool isAdmin)
        {
            var order = await _context.Orders
                .Include(o => o.OrderItems)
                .FirstOrDefaultAsync(o => o.Id == orderId);
            if (order == null)
                throw new NotFoundException("Заказ не найден");
            if (!isAdmin && order.UserId != userId)
                throw new ForbiddenException("Нет доступа к этому заказу");
            return new OrderResponseDto
            {
                Id = order.Id,
                Status = order.Status.ToString(),
                TotalPrice = order.TotalPrice,
                CreatedAt = order.CreatedAt,
                Items = order.OrderItems.Select(i => new OrderItemResponseDto
                {
                    ProductId = i.ProductId,
                    Quantity = i.Quantity,
                    PriceAtPurchase = i.PriceAtPurchase
                }).ToList()
            };
        }

        private bool IsValidTransition(OrderStatus current, OrderStatus next)
        {
            return current switch
            {
                OrderStatus.Created => next == OrderStatus.Paid || next == OrderStatus.Cancelled,
                OrderStatus.Paid => next == OrderStatus.Shipped || next == OrderStatus.Cancelled,
                OrderStatus.Shipped => next == OrderStatus.Completed,
                OrderStatus.Completed => false,
                OrderStatus.Cancelled => false,
                _ => false
            };
        }

        public async Task ChangeStatusAsync(int orderId, OrderStatus newStatus)
        {
            var order = await _context.Orders
                .Include(o => o.OrderItems)
                .FirstOrDefaultAsync(o => o.Id == orderId);
            if (order == null)
                throw new NotFoundException("Заказ не найден");
            if (order.Status == OrderStatus.Completed || order.Status == OrderStatus.Cancelled)
                throw new ConflictException("Нельзя изменить финальный статус");
            if (!IsValidTransition(order.Status, newStatus))
                throw new ConflictException($"Нельзя изменить статус с {order.Status} на {newStatus}");
            if (newStatus == OrderStatus.Cancelled)
            {
                foreach (var item in order.OrderItems)
                {
                    var product = await _context.Products.FindAsync(item.ProductId);
                    product.Stock += item.Quantity;
                }
            }
            order.Status = newStatus;
            await _context.SaveChangesAsync();
        }

        public async Task CancelOrderAsync(int orderId, string userId)
        {
            var order = await _context.Orders
                .Include(o => o.OrderItems)
                .FirstOrDefaultAsync(o => o.Id == orderId);

            if (order == null)
                throw new NotFoundException("Заказ не найден");

            if (order.UserId != userId)
                throw new ForbiddenException("Нет доступа к этому заказу");

            if (order.Status == OrderStatus.Shipped || order.Status == OrderStatus.Completed)
                throw new ConflictException("Нельзя отменить отправленный или завершённый заказ");

            if (order.Status == OrderStatus.Cancelled)
                throw new ConflictException("Заказ уже отменён");

            foreach (var item in order.OrderItems)
            {
                var product = await _context.Products.FindAsync(item.ProductId);
                product.Stock += item.Quantity;
            }

            order.Status = OrderStatus.Cancelled;
            await _context.SaveChangesAsync();
        }
    }
}
