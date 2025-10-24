using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace CoreLayer.DTOs.EngineDto;

public class CreateEngineDto
{
    [Required]
    public string? EngineCode { get; set; }
    [Required]
    public int PowerHp { get; set; }
    [Required]
    public string? FuelType { get; set; }
}