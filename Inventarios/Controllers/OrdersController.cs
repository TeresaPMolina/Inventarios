using InventariosBLL.DTOs;
using Inventarios_MVC.Services;
using Microsoft.AspNetCore.Mvc;

namespace Inventarios_MVC.Controllers
{
    public class OrdersController : Controller
    {
        private readonly OrderApiService _api;

        public OrdersController(OrderApiService api)
        {
            _api = api;
        }

        // ============================
        // LISTADO DE ÓRDENES
        // ============================
        public async Task<IActionResult> Index()
        {
            var orders = await _api.GetAllAsync();
            return View(orders);
        }

        // ============================
        // CREAR ÓRDEN - GET
        // ============================
        public IActionResult Create()
        {
            var model = new OrderCreateDTO
            {
                Items = new List<OrderItemCreateDTO> { new OrderItemCreateDTO() }
            };

            return View(model);
        }

        // ============================
        // CREAR ÓRDEN - POST
        // ============================
        [HttpPost]
        public async Task<IActionResult> Create(OrderCreateDTO dto)
        {
            
            if (dto.Items == null || dto.Items.Count == 0)
            {
                ModelState.AddModelError("", "Debe agregar al menos un producto");
                return View(dto);
            }

            // Validación: cantidades > 0***
            foreach (var item in dto.Items)
            {
                if (item.Quantity <= 0)
                {
                    ModelState.AddModelError("", "La cantidad debe ser mayor que 0");
                    return View(dto);
                }
            }

            try
            {
                // Llamamos al API para crear la orden****
                var ok = await _api.CreateAsync(dto);

                if (!ok)
                {
                    ModelState.AddModelError("", "Error al crear la orden");
                    return View(dto);
                }

                // Redirige a Success (sin pasar modelo)***
                return RedirectToAction("Success");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(dto);
            }
        }

        // ============================
        // VISTA DE ÉXITO
        // ============================
        public IActionResult Success()
        {
            return View();
        }

        // ============================
        // DETALLES DE ÓRDEN - GET
        // ============================
        public async Task<IActionResult> Details(int id)
        {
            var order = await _api.GetByIdAsync(id);

            if (order == null) return NotFound();

            return View(order);
        }
    }
}