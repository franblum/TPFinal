using CatalogoApi.Data;
using CatalogoApi.Models;
using Microsoft.EntityFrameworkCore;

namespace CatalogoApi.Dao
{
    // Implementación de IProductoDao utilizando Entity Framework Core y LINQ
    public class ProductoDao : IProductoDao
    {
        private readonly AppDbContext _context;

        public ProductoDao(AppDbContext context)
        {
            _context = context;
        }

        // Obtiene productos activos (y opcionalmente filtrados por nombre) mediante consulta LINQ
        public async Task<List<Producto>> ObtenerTodosAsync(string? buscar = null)
        {
            var query = _context.Productos
                .Include(p => p.Categoria)
                .Where(p => p.Activo);

            if (!string.IsNullOrWhiteSpace(buscar))
            {
                var patron = $"%{buscar.Trim()}%";
                query = query.Where(p => p.Nombre != null && EF.Functions.Like(p.Nombre, patron));
            }

            return await query
                .OrderBy(p => p.Nombre)
                .ToListAsync();
        }

        public async Task<Producto?> ObtenerPorIdAsync(long id)
        {
            return await _context.Productos
                .Include(p => p.Categoria)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<Producto> CrearAsync(Producto producto)
        {
            producto.Activo = true;
            _context.Productos.Add(producto);
            await _context.SaveChangesAsync();
            return producto;
        }

        public async Task<bool> ActualizarAsync(long id, Producto producto)
        {
            var existente = await _context.Productos.FindAsync(id);

            if (existente is null)
            {
                return false;
            }

            existente.Nombre = producto.Nombre;
            existente.Precio = producto.Precio;
            existente.Stock = producto.Stock;
            existente.CategoriaId = producto.CategoriaId;
            existente.Activo = producto.Activo;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> EliminarAsync(long id)
        {
            var producto = await _context.Productos.FindAsync(id);

            if (producto is null)
            {
                return false;
            }

            _context.Productos.Remove(producto);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
