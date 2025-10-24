using System.ComponentModel.DataAnnotations;

namespace CoreLayer.DTOs.OrderDto;

public class OrderDto
{
    public int OrderId { get; set; }
    [DataType(DataType.Date)]
    public DateTime OrderDate { get; set; }
    public decimal Price { get; set; }
    public int UserId { get; set; }
    public int CarId { get; set; }
}