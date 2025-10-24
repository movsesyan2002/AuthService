using CoreLayer.DTOs.EngineDto;
using CoreLayer.Interfaces.ServiceInterfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AuthServiceWeb.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EngineGatewayController : ControllerBase
{
    private readonly IEngineGatewayService _service;
    private readonly ILogger<EngineGatewayController> _logger;

    public EngineGatewayController(IEngineGatewayService service, ILogger<EngineGatewayController> logger)
    {
        _service = service;
        _logger = logger;
    }

    [HttpGet("GetAllEngines")]
    [Authorize]
    public async Task<ActionResult<IEnumerable<EngineDto>>> GetAllEngines()
    {
        var token = Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
        var engines = await _service.GetAllEnginesAsync(token);

        if (engines == null || !engines.Any())
            return NotFound("No engines found");

        return Ok(engines);
    }

    [HttpGet("GetEngineById/{id:int}")]
    [Authorize]
    public async Task<ActionResult<EngineDto>> GetEngineById(int id)
    {
        var token = Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
        var engine = await _service.GetEngineByIdAsync(token, id);

        if (engine == null)
            return NotFound($"Engine with id {id} not found");

        return Ok(engine);
    }

    [HttpPost("CreateEngine")]
    [Authorize]
    public async Task<ActionResult<EngineDto>> CreateEngine([FromBody] CreateEngineDto dto)
    {
        var token = Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
        var engine = await _service.CreateEngineAsync(token, dto);

        if (engine == null)
            return BadRequest("Failed to create engine");

        return CreatedAtAction(nameof(GetEngineById), new { id = engine.EngineId }, engine);
    }
}