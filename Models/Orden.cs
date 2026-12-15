using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace e_commerce.Models
{
    // Orden de compra: se crea al finalizar la compra y queda guardada en la base de datos
    public class Orden
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int NroOrden { get; set; }

        // Usuario que hizo la compra (FK al DNI)
        [Required]
        [ForeignKey("Usuario")]
        public string UsuarioDNI { get; set; } = "";
        public Usuario? Usuario { get; set; }

        // Fecha y hora de la compra. En las vistas se muestra en formato ISO 8601 con ToString("o")
        public DateTime FechaOrden { get; set; }

        [Required(ErrorMessage = "La dirección de entrega es obligatoria")]
        [StringLength(200, MinimumLength = 10, ErrorMessage = "La dirección debe tener entre 10 y 200 caracteres")]
        public string DireccionEntrega { get; set; } = "";

        [Required(ErrorMessage = "El código postal es obligatorio")]
        [MaxLength(20)]
        public string CodPostalEntrega { get; set; } = "";

        // Se calcula en el servidor al confirmar la compra (no se confía en lo que manda el navegador)
        public double Total { get; set; }

        // Cantidad total de unidades compradas
        public int CantProd { get; set; }

        // Detalle de la orden: una orden tiene 1..n items
        public List<OrdenItem> Items { get; set; } = new();
    }
}
