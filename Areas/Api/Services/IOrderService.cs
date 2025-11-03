using EcommerceCheckOut.MVC.Models;
using EcommerceCheckOut.MVC.Models.DTOs;

namespace EcommerceCheckOut.MVC.Services
{
    public interface IOrderService
    {
        Task<OrderResponse> CreateOrderAsync(int userId, CreateOrderRequest request);
        Task<OrderResponse?> GetOrderByIdAsync(int orderId, int userId);
        Task<List<OrderResponse>> GetUserOrdersAsync(int userId);
        Task<bool> UpdateOrderStatusAsync(int orderId, OrderStatus status);
    }
}
