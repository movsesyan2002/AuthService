using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using CoreLayer.DTOs.OrderDto;
using CoreLayer.Exceptions;
using CoreLayer.Interfaces.ServiceInterfaces;
using Microsoft.Extensions.Logging;

namespace AuthServiceApplication.Services;

public class OrderGatewayService : IOrderGetewayService
{
    private readonly IHttpClientFactory _clientFactory;
    private readonly ILogger<OrderGatewayService> _logger;

    public OrderGatewayService(IHttpClientFactory factory, ILogger<OrderGatewayService> logger)
    {
        _clientFactory = factory;
        _logger = logger;
    }

    public async Task<IEnumerable<OrderDto>?> GelAllOrdersAsync(string token)
    {
        var client = _clientFactory.CreateClient("NewCarShowRoom");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var response = await client.GetAsync("api/Order/GetAllCars");
        if (!response.IsSuccessStatusCode)
        {
            _logger.LogWarning("Failed to fetch orders: {Status}", response.StatusCode);
            throw new EntityNotFoundException("Failed to fetch orders");
        }

        var json = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<IEnumerable<OrderDto>>(json,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
    }

    public async Task<OrderDto?> CreateOrderAsync(string token, CreateOrderDto dto)
    {
        var client = _clientFactory.CreateClient("NewCarShowRoom");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var json = JsonSerializer.Serialize(dto);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await client.PostAsync("api/Order/CreateOrder", content);

        if (!response.IsSuccessStatusCode)
        {
            _logger.LogWarning("Failed to create order: {Status}", response.StatusCode);
            throw new CreationFailed("Failed to create order");
        }

        var result = await response.Content.ReadAsStringAsync();

        return JsonSerializer.Deserialize<OrderDto>(result,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
    }

    public async Task<IEnumerable<OrderDto>?> GetOrdersByUserIdAsync(string token, int userId)
    {

        var client = _clientFactory.CreateClient("NewCarShowRoom");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        
        var response = await client.GetAsync($"api/Order/GetOrderByUserId{userId}");
        if (!response.IsSuccessStatusCode)
        {
            _logger.LogWarning("Failed to get orders by userId {UserId}: {Status}", userId, response.StatusCode);
            throw new EntityNotFoundException("Failed to get orders by userId");
        }

        var result = await response.Content.ReadAsStringAsync();

        return JsonSerializer.Deserialize<IEnumerable<OrderDto>>(result,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
    }
    
    
}