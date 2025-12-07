using InventariosBLL.DTOs;
using InventariosBLL.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace InventariosAPI.Controllers
{
    [ApiController]
    [Route("api/products")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _service;

        public ProductsController(IProductService service)
        {
            _service = service;
        }

        // GET: api/products****
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductDTO>>> GetAll()
        {
            var products = await _service.GetAllAsync();
            return Ok(products);
        }

        // GET: api/products/5****
        [HttpGet("{id:int}")]
        public async Task<ActionResult<ProductDTO>> GetById(int id)
        {
            var product = await _service.GetByIdAsync(id);

            if (product == null)
                return NotFound($"Producto con ID {id} no existe.");

            return Ok(product);
        }

        // POST: api/products***
        [HttpPost]
        public async Task<ActionResult<ProductDTO>> Create(ProductCreateDTO dto)
        {
            var created = await _service.CreateAsync(dto);

            return CreatedAtAction(nameof(GetById),
                new { id = created.Id },
                created);
        }

        // PUT: api/products/5****
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, ProductUpdateDTO dto)
        {
            try
            {
                await _service.UpdateAsync(id, dto);
                return NoContent();
            }
            catch
            {
                return NotFound($"Producto {id} no encontrado.");
            }
        }

        // PUT: api/products/5/stock/add****
        [HttpPut("{id:int}/stock/add")]
        public async Task<IActionResult> AddStock(int id, [FromQuery] int amount)
        {
            var ok = await _service.AddStockAsync(id, amount);

            if (!ok)
                return BadRequest("No se pudo agregar el stock.");

            return NoContent();
        }

        // PUT: api/products/5/stock/subtract****
        [HttpPut("{id:int}/stock/subtract")]
        public async Task<IActionResult> SubtractStock(int id, [FromQuery] int amount)
        {
            var ok = await _service.SubtractStockAsync(id, amount);

            if (!ok)
                return BadRequest("No hay suficiente stock.");

            return NoContent();
        }

        // GET: api/products/5/stock/check?amount=3****
        [HttpGet("{id:int}/stock/check")]
        public async Task<IActionResult> CheckStock(int id, [FromQuery] int amount = 1)
        {
            var ok = await _service.HasStockAsync(id, amount);

            return Ok(new
            {
                productId = id,
                required = amount,
                hasStock = ok
            });
        }
    }
}
