using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using CoreLayer.DTOs.EngineDto;
using CoreLayer.Interfaces.ServiceInterfaces;
using Microsoft.Extensions.Logging;

namespace AuthServiceApplication.Services;

public class EngineGatewayService : IEngineGatewayService
{
    private readonly IHttpClientFactory _clientFactory;
    private readonly ILogger<EngineGatewayService> _logger;

    public EngineGatewayService(IHttpClientFactory clientFactory, ILogger<EngineGatewayService> logger)
    {
        _clientFactory = clientFactory;
        _logger = logger;
    }

    public async Task<IEnumerable<EngineDto>?> GetAllEnginesAsync(string token)
    {
        var client = _clientFactory.CreateClient("NewCarShowRoom");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var response = await client.GetAsync("api/Engine/GetAllEngines");
        if (!response.IsSuccessStatusCode)
        {
            _logger.LogWarning("Failed to fetch engines: {Status}", response.StatusCode);
            return null;
        }

        var json = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<IEnumerable<EngineDto>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
    }

    public async Task<EngineDto?> GetEngineByIdAsync(string token, int id)
    {
        var client = _clientFactory.CreateClient("NewCarShowRoom");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var response = await client.GetAsync($"api/Engine/GetEngineById/{id}");
        if (!response.IsSuccessStatusCode)
        {
            _logger.LogWarning("Engine with id {Id} not found: {Status}", id, response.StatusCode);
            return null;
        }

        var json = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<EngineDto>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
    }
    
    
    public async Task<EngineDto> CreateEngineAsync(string token, CreateEngineDto dto)
    {
        var client = _clientFactory.CreateClient("NewCarShowRoom");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var json = JsonSerializer.Serialize(dto, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await client.PostAsync("api/Engine/CreateEngine", content);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception($"Engine creation failed: {response.StatusCode} - {error}");
        }

        var responseContent = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<EngineDto>(responseContent, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        })!;
    }

}
