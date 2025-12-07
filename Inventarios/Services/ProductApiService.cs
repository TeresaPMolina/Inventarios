using InventariosBLL.DTOs;
using System.Net.Http.Json;

namespace Inventarios_MVC.Services
{
    public class ProductApiService
    {
        private readonly HttpClient _http;

        public ProductApiService(HttpClient http)
        {
            _http = http;
        }

        // ============================
        // GET: api/products
        // ============================
        public async Task<List<ProductDTO>> GetAllAsync()
        {
            var list = await _http.GetFromJsonAsync<List<ProductDTO>>("api/products");
            return list ?? new List<ProductDTO>();
        }

        // ============================
        // GET: api/products/{id}
        // ============================
        public async Task<ProductDTO?> GetByIdAsync(int id)
        {
            return await _http.GetFromJsonAsync<ProductDTO>($"api/products/{id}");
        }

        // ============================
        // POST: api/products
        // ============================
        public async Task<bool> CreateAsync(ProductCreateDTO dto)
        {
            var response = await _http.PostAsJsonAsync("api/products", dto);
            return response.IsSuccessStatusCode;
        }

        // ============================
        // PUT: api/products/{id}
        // ============================
        public async Task<bool> UpdateAsync(int id, ProductUpdateDTO dto)
        {
            var response = await _http.PutAsJsonAsync($"api/products/{id}", dto);
            return response.IsSuccessStatusCode;
        }

        // ============================
        // DELETE: api/products/{id}
        // ============================
        public async Task<bool> DeleteAsync(int id)
        {
            var response = await _http.DeleteAsync($"api/products/{id}");
            return response.IsSuccessStatusCode;
        }

        // ============================
        // PUT: api/products/{id}/stock/add
        // CORREGIDO — ENVÍA quantity Y amount
        // ============================
        public async Task<bool> AddStockAsync(int id, int amount)
        {
            var body = new
            {
                quantity = amount,  // el nombre más común en APIs
                amount = amount     // por si tu API usa "amount"
            };

            var response = await _http.PutAsJsonAsync(
                $"api/products/{id}/stock/add",
                body
            );

            return response.IsSuccessStatusCode;
        }

        // ============================
        // GET: api/products/{id}/stock?required=x
        // ============================
        public async Task<bool> HasStockAsync(int id, int required = 1)
        {
            var res = await _http.GetAsync($"api/products/{id}/stock?required={required}");
            if (!res.IsSuccessStatusCode) return false;

            var o = await res.Content.ReadFromJsonAsync<Dictionary<string, bool>>();

            if (o != null && o.TryGetValue("hasStock", out var val))
                return val;

            return false;
        }
    }
}