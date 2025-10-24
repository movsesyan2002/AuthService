using System.ComponentModel.DataAnnotations;

namespace CoreLayer.DTOs.OrderDto;

public class CreateOrderDto
{
    public int CarId { get; set; }
    public int UserId { get; set; }
    [DataType(DataType.Date)]
    public DateTime OrderDate { get; set; }
    public decimal Price { get; set; }
    public IEnumerable<int>? EngineIds { get; set; }
}