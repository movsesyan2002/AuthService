using CoreLayer.DTOs.CarDto;

namespace CoreLayer.Interfaces.ServiceInterfaces;

public interface ICarGetewayService
{
    Task<IEnumerable<CarDto>?> GetAllCarsAsync(string token);
    Task<CarDto?> GetCarByIdAsync(string token, int id);
    Task<IEnumerable<CarDto>?> GetCarsByYearRangeAsync(string token, int fromYear, int toYear);
    Task<CarDto?> CreateCar(string token, CreateCarDto dto);
}