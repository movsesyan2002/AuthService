using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using AuthServiceApplication.Services;
using CoreLayer.DTOs.OrderDto;
using CoreLayer.Interfaces.ServiceInterfaces;

namespace AuthServiceWeb.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrderGatewayController : ControllerBase
{
    private readonly IOrderGetewayService _gatewayService;

    public OrderGatewayController(IOrderGetewayService gatewayService)
    {
        _gatewayService = gatewayService;
    }

    [HttpGet("GetAll")]
    [Authorize]
    public async Task<IActionResult> GetAllOrders()
    {
        var token = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
        var result = await _gatewayService.GelAllOrdersAsync(token);
        return Ok(result);
    }

    [HttpPost("Create")]
    [Authorize(Roles = "User,Admin")]
    public async Task<IActionResult> CreateOrder([FromBody] CreateOrderDto dto)
    {
        var token = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier); // from JWT

        if (userId == null)
            return Unauthorized("User ID not found in token.");

        dto.UserId = int.Parse(userId);

        var result = await _gatewayService.CreateOrderAsync(token, dto);
        return Ok(result);
    }

    [HttpGet("MyOrders")]
    [Authorize]
    public async Task<IActionResult> GetMyOrders()
    {
        var token = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (userId == null)
            return Unauthorized("User ID not found in token.");

        var result = await _gatewayService.GetOrdersByUserIdAsync(token, int.Parse(userId));
        return Ok(result);
    }
}