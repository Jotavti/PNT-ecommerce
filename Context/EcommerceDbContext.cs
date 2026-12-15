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

            // Usuarios iniciales: el administrador (ABM de productos y usuarios)
            // y un cliente de prueba para hacer compras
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
            },
            new Usuario
            {
                DNI = "39204279",
                Password = "1234",
                Nombre = "Juan",
                Apellido = "Cliente",
                Correo = "cliente@tienda.com",
                Domicilio = "Av. Corrientes 1234",
                CodigoPostal = "1043",
                Telefono = 1122334455,
                Rol = "Cliente"
            });
        }
    }
}
