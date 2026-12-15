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

            // Orden -> Usuario (muchas órdenes por usuario). Restrict: no se puede borrar
            // un usuario que ya tiene compras, para no perder el historial.
            modelBuilder.Entity<Orden>()
                .HasOne(o => o.Usuario)
                .WithMany(u => u.Ordenes)
                .HasForeignKey(o => o.UsuarioDNI)
                .OnDelete(DeleteBehavior.Restrict);

            // OrdenItem -> Orden (si se borra la orden, se borra su detalle)
            modelBuilder.Entity<OrdenItem>()
                .HasOne(i => i.Orden)
                .WithMany(o => o.Items)
                .HasForeignKey(i => i.NroOrden)
                .OnDelete(DeleteBehavior.Cascade);

            // OrdenItem -> Producto. Restrict: no se puede borrar un producto que ya se vendió
            modelBuilder.Entity<OrdenItem>()
                .HasOne(i => i.Producto)
                .WithMany()
                .HasForeignKey(i => i.ProductoId)
                .OnDelete(DeleteBehavior.Restrict);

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
                Rol = Roles.Admin
            });
        }
    }
}
