using InventariosBLL.DTOs;
using System.Net.Http.Json;

namespace Inventarios_MVC.Services
{
    public class OrderApiService
    {
        private readonly HttpClient _http;

        public OrderApiService(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<OrderDTO>> GetAllAsync()
        {
            return await _http.GetFromJsonAsync<List<OrderDTO>>("api/orders");
        }

        public async Task<OrderDTO?> GetByIdAsync(int id)
        {
            return await _http.GetFromJsonAsync<OrderDTO>($"api/orders/{id}");
        }

        public async Task<bool> CreateAsync(OrderCreateDTO dto)
        {
            var response = await _http.PostAsJsonAsync("api/orders", dto);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> CancelAsync(int id)
        {
            var response = await _http.PutAsync($"api/orders/{id}/cancel", null);
            return response.IsSuccessStatusCode;
        }
    }
}