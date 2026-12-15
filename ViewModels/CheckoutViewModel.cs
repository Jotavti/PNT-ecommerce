using e_commerce.Models;
using System.ComponentModel.DataAnnotations;

namespace e_commerce.ViewModels
{
    // Lo que se muestra y se completa en la pantalla de "Finalizar compra"
    public class CheckoutViewModel
    {
        [Required(ErrorMessage = "La dirección de entrega es obligatoria")]
        [StringLength(200, MinimumLength = 10, ErrorMessage = "La dirección debe tener entre 10 y 200 caracteres")]
        [Display(Name = "Dirección de entrega")]
        public string DireccionEntrega { get; set; } = "";

        [Required(ErrorMessage = "El código postal es obligatorio")]
        [MaxLength(20, ErrorMessage = "Máx. 20 caracteres")]
        [Display(Name = "Código postal")]
        public string CodPostalEntrega { get; set; } = "";

        // Solo para mostrar el resumen (no viene del formulario)
        public Carrito Carrito { get; set; } = new();
    }
}
