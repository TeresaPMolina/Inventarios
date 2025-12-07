using InventariosBLL.DTOs;
using InventariosBLL.Interfaces;
using InventariosDAL.Entidades;
using InventariosDAL.Repositorios;

namespace InventariosBLL.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepositorio _repo;

        public ProductService(IProductRepositorio repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<ProductDTO>> GetAllAsync()
        {
            var products = await _repo.GetAllAsync();

            return products.Select(p => new ProductDTO
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                Stock = p.Stock,
                IsAvailable = p.IsAvailable
            });
        }

        public async Task<ProductDTO?> GetByIdAsync(int id)
        {
            var p = await _repo.GetByIdAsync(id);
            if (p == null) return null;

            return new ProductDTO
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                Stock = p.Stock,
                IsAvailable = p.IsAvailable
            };
        }

        public async Task<ProductDTO> CreateAsync(ProductCreateDTO dto)
        {
            var p = new Product
            {
                Name = dto.Name,
                Description = dto.Description,
                Price = dto.Price,
                Stock = dto.Stock,
                IsAvailable = dto.Stock > 0
            };

            await _repo.AddAsync(p);

            return new ProductDTO
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                Stock = p.Stock,
                IsAvailable = p.IsAvailable
            };
        }

        public async Task UpdateAsync(int id, ProductUpdateDTO dto)
        {
            var p = await _repo.GetByIdAsync(id);
            if (p == null) throw new Exception("Producto no encontrado");

            p.Name = dto.Name;
            p.Description = dto.Description;
            p.Price = dto.Price;
            p.Stock = dto.Stock;
            p.IsAvailable = dto.Stock > 0;

            await _repo.UpdateAsync(p);
        }

        // ================================
        //   MÉTODOS  DE STOCK
        // ================================

        public async Task<bool> AddStockAsync(int productId, int amount)
        {
            var p = await _repo.GetByIdAsync(productId);
            if (p == null || amount <= 0)
                return false;

            p.Stock += amount;
            p.IsAvailable = p.Stock > 0;

            await _repo.UpdateAsync(p);
            return true;
        }

        public async Task<bool> SubtractStockAsync(int productId, int amount)
        {
            var p = await _repo.GetByIdAsync(productId);
            if (p == null || amount <= 0)
                return false;

            if (p.Stock < amount)
                return false; 

            p.Stock -= amount;
            p.IsAvailable = p.Stock > 0;

            await _repo.UpdateAsync(p);
            return true;
        }

        public async Task<bool> HasStockAsync(int productId, int amount)
        {
            var p = await _repo.GetByIdAsync(productId);
            if (p == null)
                return false;

            return p.Stock >= amount;
        }
    }
}