using Inventarios_MVC.Services;
using InventariosBLL.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace Inventarios_MVC.Controllers
{
    public class ProductsController : Controller
    {
        private readonly ProductApiService _api;

        public ProductsController(ProductApiService api)
        {
            _api = api;
        }

        // ============================
        // LISTA DE PRODUCTOS
        // ============================
        public async Task<IActionResult> Index()
        {
            var products = await _api.GetAllAsync();

            if (TempData["StockMsg"] != null)
                ViewBag.StockMsg = TempData["StockMsg"];

            if (TempData["msg"] != null)
                ViewBag.Msg = TempData["msg"];

            return View(products);
        }

        // ============================
        // CREAR PRODUCTO - GET
        // ============================
        public IActionResult Create()
        {
            return View();
        }

        // CREAR PRODUCTO - POST
        [HttpPost]
        public async Task<IActionResult> Create(ProductCreateDTO dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            var ok = await _api.CreateAsync(dto);

            if (!ok)
            {
                ModelState.AddModelError("", "No se pudo crear el producto");
                return View(dto);
            }

            TempData["msg"] = "✔ Producto creado correctamente.";
            return RedirectToAction("Index");
        }

        // ============================
        // EDITAR PRODUCTO - GET
        // ============================
        public async Task<IActionResult> Edit(int id)
        {
            var product = await _api.GetByIdAsync(id);
            if (product == null) return NotFound();

            var dto = new ProductUpdateDTO
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                Stock = product.Stock
            };

            return View(dto);
        }

        // ============================
        // EDITAR PRODUCTO - POST
        // ============================
        [HttpPost]
        public async Task<IActionResult> Edit(ProductUpdateDTO dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            var ok = await _api.UpdateAsync(dto.Id, dto);

            if (!ok)
            {
                ModelState.AddModelError("", "No se pudo actualizar el producto.");
                return View(dto);
            }

            TempData["msg"] = "✔ Producto actualizado correctamente.";
            return RedirectToAction("Index");
        }

        // ============================
        // AGREGAR STOCK - GET
        // ============================
        public async Task<IActionResult> AddStock(int id)
        {
            var product = await _api.GetByIdAsync(id);
            if (product == null) return NotFound();

            ViewBag.ProductName = product.Name;
            ViewBag.ProductId = product.Id;

            return View();
        }

        // ============================
        // AGREGAR STOCK - POST
        // ============================
        [HttpPost]
        public async Task<IActionResult> AddStockConfirmed(int id, int amount)
        {
            var product = await _api.GetByIdAsync(id);
            if (product == null) return NotFound();

            // Validación
            if (amount <= 0)
            {
                ModelState.AddModelError("", "La cantidad debe ser mayor a 0");
                ViewBag.ProductName = product.Name;
                ViewBag.ProductId = product.Id;
                return View("AddStock");
            }

            var ok = await _api.AddStockAsync(id, amount);

            if (!ok)
            {
                ModelState.AddModelError("", "No se pudo agregar stock.");
                ViewBag.ProductName = product.Name;
                ViewBag.ProductId = product.Id;
                return View("AddStock");
            }

            TempData["msg"] = "✔ Stock actualizado correctamente.";
            return RedirectToAction("Index");
        }

        // ============================
        // CHECK STOCK
        // ============================
        public async Task<IActionResult> CheckStock(int id)
        {
            bool hasStock = await _api.HasStockAsync(id, 1);

            TempData["StockMsg"] = hasStock
                ? "✔ Sí hay stock disponible."
                : "✖ NO hay stock disponible.";

            return RedirectToAction("Index");
        }
    }
}