using CoreLayer.DTOs.OrderDto;

namespace CoreLayer.Interfaces.ServiceInterfaces;

public interface IOrderGetewayService
{
    Task<IEnumerable<OrderDto>?> GelAllOrdersAsync(string token);
    Task<OrderDto?> CreateOrderAsync(string token, CreateOrderDto dto);
    Task<IEnumerable<OrderDto>?> GetOrdersByUserIdAsync(string token, int userId);
}