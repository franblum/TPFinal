using CatalogoApi.Models;
using Microsoft.EntityFrameworkCore;

namespace CatalogoApi.Data
{
    // AppDbContext hereda de DbContext para gestionar la sesión con la base de datos y el cambio de estado de entidades
    public class AppDbContext : DbContext
    {
        // Constructor que recibe las opciones de configuración (cadena de conexión, proveedor SQL, etc.)
        // y se las pasa a la clase base DbContext mediante ": base(options)"
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Categoria> Categorias => Set<Categoria>();

        public DbSet<Producto> Productos => Set<Producto>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Producto>()
                .HasOne(p => p.Categoria)
                .WithMany(c => c.Productos)
                .HasForeignKey(p => p.CategoriaId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Categoria>().HasData(
                new Categoria { Id = 1, Nombre = "Electrónica" },
                new Categoria { Id = 2, Nombre = "Librería" },
                new Categoria { Id = 3, Nombre = "Hogar" }
            );
        }
    }
}
