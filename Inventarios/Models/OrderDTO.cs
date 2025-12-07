namespace Inventarios_MVC.Models
{
    public class OrderDTO
    {
        public int Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsCanceled { get; set; }
        public List<OrderItemDTO> Items { get; set; } = new();
    }
}
