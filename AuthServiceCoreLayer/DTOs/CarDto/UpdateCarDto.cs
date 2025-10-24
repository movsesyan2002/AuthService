using System.ComponentModel;

namespace CoreLayer.DTOs.CarDto;

public class UpdateCarDto
{
    [DefaultValue("")]
    public decimal Price { get; set; }
    public IEnumerable<int>? EngineIds { get; set; }
}