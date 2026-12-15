using e_commerce.Context;
using e_commerce.Models;
using e_commerce.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Text.Json;

namespace e_commerce.Controllers
{
    // Para usar el carrito hay que estar logueado
    [Authorize]
    public class CarritoController : Controller
    {
        private readonly EcommerceDbContext _context;

        public CarritoController(EcommerceDbContext context)
        {
            _context = context;
        }

        // ---------- Leer y guardar el carrito en la Session ----------
        // La Session solo guarda texto o números, así que el carrito se guarda como JSON

        private Carrito ObtenerCarrito()
        {
            string? json = HttpContext.Session.GetString("Carrito");
            if (json == null)
            {
                return new Carrito();
            }
            return JsonSerializer.Deserialize<Carrito>(json) ?? new Carrito();
        }

        private void GuardarCarrito(Carrito carrito)
        {
            HttpContext.Session.SetString("Carrito", JsonSerializer.Serialize(carrito));
            // Guardamos también la cantidad para mostrarla en el menú (_Layout)
            HttpContext.Session.SetInt32("CantidadCarrito", carrito.CantidadTotal());
        }

        // ---------- Ver el carrito ----------

        // GET: Carrito
        public IActionResult Index()
        {
            return View(ObtenerCarrito());
        }

        // ---------- Agregar un producto (con cantidad y control de stock) ----------

        // POST: Carrito/Agregar
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Agregar(int id, int cantidad = 1)
        {
            var producto = await _context.Productos.FindAsync(id);
            if (producto == null)
            {
                return NotFound();
            }

            var carrito = ObtenerCarrito();
            // Lo que ya tenía en el carrito + lo que quiere agregar no puede superar el stock
            int yaEnCarrito = carrito.BuscaProducto(id)?.Cantidad ?? 0;

            if (cantidad <= 0)
            {
                TempData["Error"] = "La cantidad debe ser mayor a 0.";
            }
            else if (!producto.TieneUnidades(yaEnCarrito + cantidad))
            {
                TempData["Error"] = $"No hay stock suficiente de {producto.Nombre}. Disponible: {producto.Stock}, ya tenés {yaEnCarrito} en el carrito.";
            }
            else
            {
                carrito.AgregaProducto(producto, cantidad);
                GuardarCarrito(carrito);
                TempData["Ok"] = $"Se agregó {cantidad} x {producto.Nombre} al carrito.";
            }

            return RedirectToAction(nameof(Index));
        }

        // ---------- Cambiar la cantidad de un producto ----------

        // POST: Carrito/Actualizar
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Actualizar(int id, int cantidad)
        {
            var carrito = ObtenerCarrito();
            var item = carrito.BuscaProducto(id);
            if (item == null)
            {
                return RedirectToAction(nameof(Index));
            }

            if (cantidad <= 0)
            {
                carrito.EliminaProducto(id);
            }
            else
            {
                var producto = await _context.Productos.FindAsync(id);
                if (producto == null || !producto.TieneUnidades(cantidad))
                {
                    TempData["Error"] = $"No hay stock suficiente de {item.Nombre}. Disponible: {producto?.Stock ?? 0}.";
                    return RedirectToAction(nameof(Index));
                }
                item.Cantidad = cantidad;
            }

            GuardarCarrito(carrito);
            return RedirectToAction(nameof(Index));
        }

        // ---------- Quitar un producto ----------

        // POST: Carrito/Quitar/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Quitar(int id)
        {
            var carrito = ObtenerCarrito();
            carrito.EliminaProducto(id);
            GuardarCarrito(carrito);
            return RedirectToAction(nameof(Index));
        }

        // ---------- Vaciar el carrito ----------

        // POST: Carrito/Vaciar
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Vaciar()
        {
            var carrito = ObtenerCarrito();
            carrito.VaciarCarrito();
            GuardarCarrito(carrito);
            return RedirectToAction(nameof(Index));
        }

        // ---------- Finalizar compra ----------

        // GET: Carrito/Checkout -> muestra el resumen y pide los datos de envío
        public async Task<IActionResult> Checkout()
        {
            var carrito = ObtenerCarrito();
            if (carrito.EstaVacio())
            {
                TempData["Error"] = "El carrito está vacío.";
                return RedirectToAction(nameof(Index));
            }

            // Proponemos el domicilio del usuario como dirección de entrega
            var usuario = await _context.Usuarios.FindAsync(DniUsuarioLogueado());
            var model = new CheckoutViewModel
            {
                Carrito = carrito,
                DireccionEntrega = usuario?.Domicilio ?? "",
                CodPostalEntrega = usuario?.CodigoPostal ?? ""
            };
            return View(model);
        }

        // POST: Carrito/Checkout -> crea la orden, descuenta stock y vacía el carrito
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout(CheckoutViewModel model)
        {
            var carrito = ObtenerCarrito();
            model.Carrito = carrito;

            if (carrito.EstaVacio())
            {
                TempData["Error"] = "El carrito está vacío.";
                return RedirectToAction(nameof(Index));
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var orden = new Orden
            {
                UsuarioDNI = DniUsuarioLogueado(),
                FechaOrden = DateTime.Now,
                DireccionEntrega = model.DireccionEntrega,
                CodPostalEntrega = model.CodPostalEntrega
            };

            foreach (var item in carrito.Items)
            {
                // Volvemos a leer el producto de la base: el stock pudo cambiar
                // desde que se agregó al carrito (otro cliente pudo comprarlo)
                var producto = await _context.Productos.FindAsync(item.ProductoId);
                if (producto == null || !producto.TieneUnidades(item.Cantidad))
                {
                    ModelState.AddModelError("", $"No hay stock suficiente de {item.Nombre}. Disponible: {producto?.Stock ?? 0}. Modificá la cantidad en el carrito.");
                    return View(model);
                }

                // Descontar stock (nunca queda negativo por la validación de arriba)
                producto.Stock -= item.Cantidad;

                orden.Items.Add(new OrdenItem
                {
                    ProductoId = producto.Id,
                    Cantidad = item.Cantidad,
                    PrecioUnitario = producto.Precio // precio actual de la base, no el del navegador
                });
            }

            // Totales calculados en el servidor
            orden.Total = carrito.CalcularTotalCarrito();
            orden.CantProd = carrito.CantidadTotal();

            // Un solo SaveChanges guarda la orden, sus items y el nuevo stock juntos:
            // si algo falla, no se guarda nada
            _context.Ordenes.Add(orden);
            await _context.SaveChangesAsync();

            // Compra terminada: vaciamos el carrito
            carrito.VaciarCarrito();
            GuardarCarrito(carrito);

            return RedirectToAction(nameof(Confirmacion), new { id = orden.NroOrden });
        }

        // GET: Carrito/Confirmacion/5 -> muestra la orden recién creada
        public async Task<IActionResult> Confirmacion(int id)
        {
            var orden = await BuscarOrdenDelUsuario(id);
            if (orden == null)
            {
                return NotFound();
            }
            return View(orden);
        }

        // GET: Carrito/MisOrdenes -> historial de compras del usuario
        public async Task<IActionResult> MisOrdenes()
        {
            var dni = DniUsuarioLogueado();
            var ordenes = await _context.Ordenes
                .Where(o => o.UsuarioDNI == dni)
                .Include(o => o.Items).ThenInclude(i => i.Producto)
                .OrderByDescending(o => o.FechaOrden)
                .ToListAsync();
            return View(ordenes);
        }

        // ---------- Auxiliares ----------

        // DNI del usuario logueado (lo guardamos como claim NameIdentifier en el login)
        private string DniUsuarioLogueado()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
        }

        // Solo deja ver órdenes propias (un usuario no puede ver la orden de otro cambiando el número en la URL)
        private async Task<Orden?> BuscarOrdenDelUsuario(int nroOrden)
        {
            var dni = DniUsuarioLogueado();
            return await _context.Ordenes
                .Include(o => o.Items).ThenInclude(i => i.Producto)
                .FirstOrDefaultAsync(o => o.NroOrden == nroOrden && o.UsuarioDNI == dni);
        }
    }
}
