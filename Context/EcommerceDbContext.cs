using e_commerce.Models;
using Microsoft.EntityFrameworkCore;

namespace e_commerce.Context
{
    public class EcommerceDbContext : DbContext
    {
        public EcommerceDbContext(DbContextOptions<EcommerceDbContext> options) : base(options)
        {
        }

        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Producto> Productos { get; set; }
        public DbSet<Orden> Ordenes { get; set; }
        public DbSet<OrdenItem> OrdenItems { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Usuario administrador inicial, para poder entrar al ABM de productos
            modelBuilder.Entity<Usuario>().HasData(new Usuario
            {
                DNI = "11111111",
                Password = "admin1234",
                Nombre = "Admin",
                Apellido = "Tienda",
                Correo = "admin@tienda.com",
                Domicilio = "Sin domicilio",
                CodigoPostal = "0000",
                Telefono = 0,
                Rol = "Admin"
            });
        }
    }
}
