using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace e_commerce.Models
{
    // Una línea del detalle de la orden
    public class OrdenItem
    {
        [Key]
        public int Id { get; set; }

        // [ForeignKey] le indica a EF que NroOrden es la clave foránea hacia Orden
        [ForeignKey("Orden")]
        public int NroOrden { get; set; }
        public Orden? Orden { get; set; }

        public int ProductoId { get; set; }
        public Producto? Producto { get; set; }

        public int Cantidad { get; set; }

        // Se copia el precio del momento de la compra: si después cambia el precio
        // del producto, la orden vieja sigue mostrando lo que realmente se pagó
        public double PrecioUnitario { get; set; }

        [NotMapped]
        public double Subtotal
        {
            get { return PrecioUnitario * Cantidad; }
        }
    }
}
