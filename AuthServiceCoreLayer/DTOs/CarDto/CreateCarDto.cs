using System.ComponentModel.DataAnnotations;

namespace CoreLayer.DTOs.CarDto;

public class CreateCarDto
{
    [Required]
    public string? Name { get; set; }
    [Required]
    public string? ModelName { get; set; }
    [Required]
    public string? ModelCode { get; set; }
    [Required]
    public decimal Price { get; set; }
    [Required]
    public string? Color { get; set; }

    [DataType(DataType.Date)]
    public DateTime Year { get; set; }
    [Required]
    public IEnumerable<int>? Engines { get; set; }
}