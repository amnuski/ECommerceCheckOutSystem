using Microsoft.EntityFrameworkCore;
using EcommerceCheckOut.MVC.Data;
using EcommerceCheckOut.MVC.Models;
using EcommerceCheckOut.MVC.Models.DTOs;

namespace EcommerceCheckOut.MVC.Services
{
    public class OrderService : IOrderService
    {
        private readonly AppDbContext _context;
        private readonly IRabbitMQService _rabbitMQ;
        private readonly ILogger<OrderService> _logger;

        public OrderService(AppDbContext context, IRabbitMQService rabbitMQ, ILogger<OrderService> logger)
        {
            _context = context;
            _rabbitMQ = rabbitMQ;
            _logger = logger;
        }

        public async Task<OrderResponse> CreateOrderAsync(int userId, CreateOrderRequest request)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var order = new Order
                {
                    UserId = userId,
                    OrderNumber = GenerateOrderNumber(),
                    Status = OrderStatus.Pending,
                    CreatedAt = DateTime.UtcNow
                };

                decimal totalAmount = 0;

                foreach (var item in request.Items)
                {
                    var product = await _context.Products.FindAsync(item.ProductId);
                    if (product == null || product.Stock < item.Quantity)
                        throw new InvalidOperationException($"Product {item.ProductId} not available");

                    var orderItem = new OrderItem
                    {
                        ProductId = item.ProductId,
                        Quantity = item.Quantity,
                        UnitPrice = product.Price,
                        TotalPrice = product.Price * item.Quantity
                    };

                    order.OrderItems.Add(orderItem);
                    totalAmount += orderItem.TotalPrice;
                    product.Stock -= item.Quantity;
                }

                order.TotalAmount = totalAmount;
                _context.Orders.Add(order);
                await _context.SaveChangesAsync();

                _rabbitMQ.PublishOrderMessage(new
                {
                    order.Id,
                    order.OrderNumber,
                    order.UserId,
                    order.TotalAmount,
                    Status = order.Status.ToString(),
                    order.CreatedAt
                }, "order-processing");

                await transaction.CommitAsync();
                _logger.LogInformation("Order created: {OrderNumber}", order.OrderNumber);

                return await MapToOrderResponse(order);
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<OrderResponse?> GetOrderByIdAsync(int orderId, int userId)
        {
            var order = await _context.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .FirstOrDefaultAsync(o => o.Id == orderId && o.UserId == userId);

            return order == null ? null : await MapToOrderResponse(order);
        }

        public async Task<List<OrderResponse>> GetUserOrdersAsync(int userId)
        {
            var orders = await _context.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();

            var responses = new List<OrderResponse>();
            foreach (var order in orders)
            {
                responses.Add(await MapToOrderResponse(order));
            }

            return responses;
        }

        public async Task<bool> UpdateOrderStatusAsync(int orderId, OrderStatus status)
        {
            var order = await _context.Orders.FindAsync(orderId);
            if (order == null) return false;

            order.Status = status;
            if (status == OrderStatus.PaymentCompleted)
                order.CompletedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            _rabbitMQ.PublishOrderMessage(new
            {
                order.Id,
                order.OrderNumber,
                Status = status.ToString(),
                UpdatedAt = DateTime.UtcNow
            }, "order-status-updates");

            return true;
        }

        private async Task<OrderResponse> MapToOrderResponse(Order order)
        {
            await _context.Entry(order).Collection(o => o.OrderItems).LoadAsync();
            foreach (var item in order.OrderItems)
                await _context.Entry(item).Reference(oi => oi.Product).LoadAsync();

            return new OrderResponse(
                order.Id,
                order.OrderNumber,
                order.TotalAmount,
                order.Status.ToString(),
                order.CreatedAt,
                order.OrderItems.Select(oi => new OrderItemResponse(
                    oi.ProductId,
                    oi.Product.Name,
                    oi.Quantity,
                    oi.UnitPrice,
                    oi.TotalPrice
                )).ToList()
            );
        }

        private string GenerateOrderNumber()
            => $"ORD-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid():N}".Substring(0, 20);
    }
}
