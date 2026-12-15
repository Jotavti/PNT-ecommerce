using e_commerce.Context;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;

namespace e_commerce
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Base de datos: por defecto SQL Server (la del proyecto).
            // Para probar en Mac/Linux sin SQL Server se usa SQLite con: dotnet run --launch-profile sqlite
            bool usarSqlite = builder.Configuration["UsarSqlite"] == "true";

            if (usarSqlite)
            {
                builder.Services.AddDbContext<EcommerceDbContext>(options => options.UseSqlite("Data Source=ecommerce.db"));
            }
            else
            {
                builder.Services.AddDbContext<EcommerceDbContext>(options => options.UseSqlServer(builder.Configuration["ConnectionStrings:EcommerceDBConnection"]));
            }

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            
            builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(options =>
                {
                    // Adónde mandar al usuario si entra a una página con [Authorize] sin estar logueado
                    options.LoginPath = "/Usuarios/Login";
                    // Adónde mandarlo si está logueado pero no tiene el rol necesario (ej: no es Admin)
                    options.AccessDeniedPath = "/Home/AccesoDenegado";
                });

            // Session: guarda el carrito de cada usuario entre un request y otro
            builder.Services.AddDistributedMemoryCache();
            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(30);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });

            var app = builder.Build();

            // Con SQLite no usamos las migraciones (están hechas para SQL Server):
            // EnsureCreated crea la base con todas las tablas y el admin inicial si todavía no existe
            if (usarSqlite)
            {
                using (var scope = app.Services.CreateScope())
                {
                    var context = scope.ServiceProvider.GetRequiredService<EcommerceDbContext>();
                    context.Database.EnsureCreated();
                }
            }

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseSession();

            app.UseAuthentication();

            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
