using CoreLayer.DTOs.EngineDto;

namespace CoreLayer.Interfaces.ServiceInterfaces;

public interface IEngineGatewayService
{
    Task<IEnumerable<EngineDto>?> GetAllEnginesAsync(string token);
    Task<EngineDto?> GetEngineByIdAsync(string token, int id);
    Task<EngineDto> CreateEngineAsync(string token, CreateEngineDto dto);
}