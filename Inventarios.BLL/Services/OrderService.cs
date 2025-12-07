using InventariosBLL.DTOs;
using InventariosBLL.Interfaces;
using InventariosDAL.Entidades;
using InventariosDAL.Repositorios;

namespace InventariosBLL.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepositorio _orderRepo;
        private readonly IProductRepositorio _productRepo;

        public OrderService(IOrderRepositorio orderRepo, IProductRepositorio productRepo)
        {
            _orderRepo = orderRepo;
            _productRepo = productRepo;
        }

        public async Task<IEnumerable<OrderDTO>> GetAllAsync()
        {
            var orders = await _orderRepo.GetAllAsync();

            return orders.Select(o => new OrderDTO
            {
                Id = o.Id,
                CreatedAt = o.CreatedAt,
                IsCanceled = o.IsCanceled,
                Items = o.Items.Select(i => new OrderItemDTO
                {
                    ProductId = i.ProductId,
                    Quantity = i.Quantity,
                    Price = i.Price
                }).ToList()
            });
        }

        public async Task<OrderDTO?> GetByIdAsync(int id)
        {
            var order = await _orderRepo.GetByIdAsync(id);

            if (order == null) return null;

            return new OrderDTO
            {
                Id = order.Id,
                CreatedAt = order.CreatedAt,
                IsCanceled = order.IsCanceled,
                Items = order.Items.Select(i => new OrderItemDTO
                {
                    ProductId = i.ProductId,
                    Quantity = i.Quantity,
                    Price = i.Price
                }).ToList()
            };
        }

        public async Task<OrderDTO> CreateAsync(OrderCreateDTO dto)
        {
            if (dto.Items == null || dto.Items.Count == 0)
                throw new Exception("La orden debe tener al menos un producto.");

            var order = new Order();

            foreach (var item in dto.Items)
            {
                // 1. Verificar si el producto existe**
                var product = await _productRepo.GetByIdAsync(item.ProductId);
                if (product == null)
                    throw new Exception($"El producto con ID {item.ProductId} no existe.");

                // 2. Verificar stock suficiente**
                if (product.Stock < item.Quantity)
                    throw new Exception($"No hay suficiente stock para el producto {product.Name}.");

                // 3. Restar stock**
                product.Stock -= item.Quantity;

                // 4. Guardar item de orden**
                order.Items.Add(new OrderItem
                {
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    Price = product.Price
                });

                // 5. Actualizar producto en BD***
                await _productRepo.UpdateAsync(product);
            }

            // 6. Guardar la orden***
            await _orderRepo.AddAsync(order);

            return new OrderDTO
            {
                Id = order.Id,
                CreatedAt = order.CreatedAt,
                IsCanceled = order.IsCanceled,
                Items = order.Items.Select(i => new OrderItemDTO
                {
                    ProductId = i.ProductId,
                    Quantity = i.Quantity,
                    Price = i.Price
                }).ToList()
            };
        }

        public async Task CancelAsync(int id)
        {
            var order = await _orderRepo.GetByIdAsync(id);

            if (order == null)
                throw new Exception("Orden no encontrada.");

            order.IsCanceled = true;

            await _orderRepo.UpdateAsync(order);
        }
    }
}