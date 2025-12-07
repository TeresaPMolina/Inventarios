namespace Inventarios_MVC.Models
{
    public class OrderCreateDTO
    {
        public List<OrderItemDTO> Items { get; set; } = new();
    }
}