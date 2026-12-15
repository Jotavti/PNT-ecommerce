namespace e_commerce.Models
{
    // Una línea del carrito: qué producto y cuántas unidades.
    // No se guarda en la base de datos, vive en la Session del usuario.
    public class ItemCarrito
    {
        public int ProductoId { get; set; }
        public string Nombre { get; set; } = "";
        public double Precio { get; set; }
        public int Cantidad { get; set; }

        // Atributo derivado (/subtotal en UML): se calcula, no se guarda
        public double Subtotal
        {
            get { return Precio * Cantidad; }
        }
    }
}
