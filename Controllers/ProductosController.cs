using CatalogoApi.Dao;
using CatalogoApi.Data;
using CatalogoApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CatalogoApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductosController : ControllerBase
    {
        private readonly IProductoDao _productoDao;
        private readonly AppDbContext _context;

        public ProductosController(IProductoDao productoDao, AppDbContext context)
        {
            _productoDao = productoDao;
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<Producto>>> GetProductos([FromQuery] string? buscar = null)
        {
            var productos = await _productoDao.ObtenerTodosAsync(buscar);
            return Ok(productos);
        }

        [HttpGet("{id:long}")]
        public async Task<ActionResult<Producto>> GetProductoPorId(long id)
        {
            var producto = await _productoDao.ObtenerPorIdAsync(id);

            if (producto is null)
            {
                return NotFound(new { mensaje = $"No se encontró un producto con el Id {id}." });
            }

            return Ok(producto);
        }

        [HttpPost]
        public async Task<ActionResult<Producto>> PostProducto([FromBody] Producto producto)
        {
            var categoriaExiste = await _context.Categorias.AnyAsync(c => c.Id == producto.CategoriaId);
            if (!categoriaExiste)
            {
                return BadRequest(new { mensaje = $"La categoría con Id {producto.CategoriaId} no existe." });
            }

            var creado = await _productoDao.CrearAsync(producto);

            return CreatedAtAction(nameof(GetProductoPorId), new { id = creado.Id }, creado);
        }

        [HttpPut("{id:long}")]
        public async Task<IActionResult> PutProducto(long id, [FromBody] Producto producto)
        {
            if (id != producto.Id)
            {
                return BadRequest(new { mensaje = "El Id de la URL no coincide con el Id del producto." });
            }

            var categoriaExiste = await _context.Categorias.AnyAsync(c => c.Id == producto.CategoriaId);
            if (!categoriaExiste)
            {
                return BadRequest(new { mensaje = $"La categoría con Id {producto.CategoriaId} no existe." });
            }

            var actualizado = await _productoDao.ActualizarAsync(id, producto);

            if (!actualizado)
            {
                return NotFound(new { mensaje = $"No se encontró un producto con el Id {id} para actualizar." });
            }

            return Ok(new { mensaje = "Producto actualizado correctamente." });
        }

        [HttpDelete("{id:long}")]
        public async Task<IActionResult> DeleteProducto(long id)
        {
            var eliminado = await _productoDao.EliminarAsync(id);

            if (!eliminado)
            {
                return NotFound(new { mensaje = $"No se encontró un producto con el Id {id} para eliminar." });
            }

            return Ok(new { mensaje = "Producto eliminado correctamente." });
        }
    }
}
