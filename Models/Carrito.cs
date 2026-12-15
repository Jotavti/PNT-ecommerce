namespace e_commerce.Models
{
    // El carrito del usuario logueado. Se guarda en la Session (no en la base de datos)
    // porque es temporal: cuando se finaliza la compra se convierte en una Orden.
    public class Carrito
    {
        public List<ItemCarrito> Items { get; set; } = new();

        // Busca un producto dentro del carrito (buscaProducto en el UML)
        public ItemCarrito? BuscaProducto(int productoId)
        {
            return Items.FirstOrDefault(i => i.ProductoId == productoId);
        }

        // Agrega un producto o suma unidades si ya estaba (agregaProducto en el UML).
        // El control de stock lo hace el controller antes de llamar a este método.
        public void AgregaProducto(Producto producto, int cantidad)
        {
            var item = BuscaProducto(producto.Id);
            if (item == null)
            {
                Items.Add(new ItemCarrito
                {
                    ProductoId = producto.Id,
                    Nombre = producto.Nombre,
                    Precio = producto.Precio,
                    Cantidad = cantidad
                });
            }
            else
            {
                item.Cantidad += cantidad;
            }
        }

        // Quita un producto del carrito (eliminaProducto en el UML)
        public bool EliminaProducto(int productoId)
        {
            var item = BuscaProducto(productoId);
            if (item == null) return false;
            Items.Remove(item);
            return true;
        }

        // Deja el carrito vacío (vaciarCarrito en el UML)
        public void VaciarCarrito()
        {
            Items.Clear();
        }

        // Suma de los subtotales (calcularTotalCarrito en el UML)
        public double CalcularTotalCarrito()
        {
            double total = 0;
            foreach (var item in Items)
            {
                total += item.Subtotal;
            }
            return total;
        }

        // Cantidad total de unidades (para mostrar en el menú)
        public int CantidadTotal()
        {
            int cantidad = 0;
            foreach (var item in Items)
            {
                cantidad += item.Cantidad;
            }
            return cantidad;
        }

        public bool EstaVacio()
        {
            return Items.Count == 0;
        }
    }
}
