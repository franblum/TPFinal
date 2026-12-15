using CatalogoApi.Models;

namespace CatalogoApi.Dao
{
    // Contrato que define las operaciones de persistencia para los productos
    public interface IProductoDao
    {
        // Obtiene los productos activos (opcionalmente filtrados por nombre) usando LINQ
        Task<List<Producto>> ObtenerTodosAsync(string? buscar = null);

        Task<Producto?> ObtenerPorIdAsync(long id);

        // Inserta un nuevo producto en la base de datos y devuelve la entidad guardada con su Id
        Task<Producto> CrearAsync(Producto producto);

        Task<bool> ActualizarAsync(long id, Producto producto);

        // Elimina o desactiva un producto por Id y devuelve true si tuvo éxito o false si no existe
        Task<bool> EliminarAsync(long id);
    }
}
