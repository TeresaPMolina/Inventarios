using System;
using System.Collections.Generic;
using System.Linq;

namespace InventariosBLL.DTOs
{
    public class OrderDTO
    {
        public int Id { get; set; }

        
        public DateTime CreatedAt { get; set; }

        public bool IsCanceled { get; set; }

        public List<OrderItemDTO> Items { get; set; } = new List<OrderItemDTO>();

        public DateTime OrderDate => CreatedAt;

        public decimal Total => Items?.Sum(i => i.LineTotal) ?? 0m;
    }
}