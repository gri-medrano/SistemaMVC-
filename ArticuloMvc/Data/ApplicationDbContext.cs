using ArticuloMvc.Models;
using Microsoft.EntityFrameworkCore;

namespace ArticuloMvc.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }

        public DbSet<Articulo> Articulos { get; set; }
        public DbSet<Categoria> Categorias { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            //relación
            modelBuilder.Entity<Articulo>()
                .HasOne(a => a.Categoria) //navegacion de articulo a categoria
                .WithMany(c => c.Articulos) //navegacion de categoria a articulos
                .HasForeignKey(a => a.CategoriaId) //clave foranea
                .OnDelete(DeleteBehavior.Restrict); //p q no se borre la categoria si tiene articulos asociados
            //precisión del precio

            modelBuilder.Entity<Articulo>()
                .Property(a => a.Precio)
                .HasColumnType("decimal(18,2)"); // 18 dígitos en total, 2 decimales

            //esto es opcional
            //Datos iniciales
            modelBuilder.Entity<Categoria>().HasData(
                new Categoria { Id = 1, Nombre = "Electrónica" },
                new Categoria { Id = 2, Nombre = "Ropa" },
                new Categoria { Id = 3, Nombre = "Alimentos" }
            );
        }

    }
}