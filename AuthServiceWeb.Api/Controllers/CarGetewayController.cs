using CoreLayer.DTOs.CarDto;
using CoreLayer.Interfaces.ServiceInterfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AuthServiceWeb.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CarGatewayController : ControllerBase
{
    private readonly ICarGetewayService _service;
    private readonly ILogger<CarGatewayController> _logger;

    public CarGatewayController(ICarGetewayService service, ILogger<CarGatewayController> logger)
    {
        _service = service;
        _logger = logger;
    }

    [HttpGet("GetAllCars")]
    [Authorize]
    public async Task<ActionResult<IEnumerable<CarDto>>> GetAllCars()
    {
        var token = Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
        var cars = await _service.GetAllCarsAsync(token);

        if (cars == null || !cars.Any())
            return NotFound("No cars found");

        return Ok(cars);
    }

    [HttpGet("GetByYearRange/{fromYear:int}/{toYear:int}")]
    [Authorize]
    public async Task<ActionResult<IEnumerable<CarDto>>> GetByYearRange(int fromYear, int toYear)
    {
        var token = Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
        var cars = await _service.GetCarsByYearRangeAsync(token, fromYear, toYear);
        
        if (cars == null || !cars.Any())
            return NotFound("No cars found");

        return Ok(cars);
    }

    [HttpGet("GetCarById/{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<CarDto>> GetCarById(int id)
    {
        var token = Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
        var car = await _service.GetCarByIdAsync(token, id);

        if (car == null)
            return NotFound($"Car with id {id} not found");

        return Ok(car);
    }

    [HttpPost("CreateCar")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<CarDto>> CreateCar([FromBody] CreateCarDto dto)
    {
        var token = Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
        var car = await _service.CreateCar(token, dto);

        if (car == null)
            return BadRequest("Failed to create car");

        return CreatedAtAction(nameof(GetCarById), new { id = car.CarId }, car);
    }
}
