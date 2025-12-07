using InventariosBLL.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace InventariosBLL.Interfaces
{
    public interface IProductService
    {
        Task<IEnumerable<ProductDTO>> GetAllAsync();
        Task<ProductDTO?> GetByIdAsync(int id);
        Task<ProductDTO> CreateAsync(ProductCreateDTO dto);
        Task UpdateAsync(int id, ProductUpdateDTO dto);

        Task<bool> AddStockAsync(int productId, int amount);
        Task<bool> SubtractStockAsync(int productId, int amount);
        Task<bool> HasStockAsync(int productId, int amount);
    }
}