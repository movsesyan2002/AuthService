using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using CoreLayer.DTOs.CarDto;
using CoreLayer.Interfaces.ServiceInterfaces;
using Microsoft.Extensions.Logging;

namespace AuthServiceApplication.Services;

public class CarGetewayService : ICarGetewayService
{
    private readonly IHttpClientFactory _clientFactory;
    private readonly ILogger<CarGetewayService> _logger;

    public CarGetewayService(IHttpClientFactory factory, ILogger<CarGetewayService> logger)
    {
        _clientFactory = factory;
        _logger = logger;
    }
    
   public async Task<IEnumerable<CarDto>?> GetAllCarsAsync(string token)
    {
        var client = _clientFactory.CreateClient("NewCarShowRoom");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var response = await client.GetAsync("api/Car/GetAllCars");
        if (!response.IsSuccessStatusCode)
        {
            _logger.LogWarning("Failed to fetch cars: {Status}", response.StatusCode);
            return null;
        }

        var json = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<IEnumerable<CarDto>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
    }

    public async Task<CarDto?> GetCarByIdAsync(string token, int id)
    {
        var client = _clientFactory.CreateClient("NewCarShowRoom");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var response = await client.GetAsync($"api/Car/GetCarById/{id}");
        if (!response.IsSuccessStatusCode)
        {
            _logger.LogWarning("Failed to fetch car by id {Id}: {Status}", id, response.StatusCode);
            return null;
        }

        var json = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<CarDto>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
    }



    public async Task<IEnumerable<CarDto>?> GetCarsByYearRangeAsync(string token, int start, int end)
    {
        var client = _clientFactory.CreateClient("NewCarShowRoom");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var response = await client.GetAsync($"api/Car/byyear/{start}/{end}");
        if (!response.IsSuccessStatusCode)
        {
            _logger.LogWarning("Failed to fetch cars by year range {Start}-{End}: {Status}", start, end, response.StatusCode);
            return null;
        }

        var json = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<IEnumerable<CarDto>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
    }

    public async Task<CarDto?> CreateCar(string token, CreateCarDto dto)
    {
        var client = _clientFactory.CreateClient("NewCarShowRoom");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var json = JsonSerializer.Serialize(dto);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await client.PostAsync("api/Car/CreateCar", content);
        
        if (!response.IsSuccessStatusCode)
        {
            _logger.LogWarning("Failed to create car: {Status}", response.StatusCode);
            return null;
        }

        var result = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<CarDto>(result, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });
    }
}