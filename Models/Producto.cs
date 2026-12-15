using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace e_commerce.Models
{
    public class Producto
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Ingreso de nombre Obligatorio")]
        [MaxLength(50, ErrorMessage = "Máx. 50 caracteres")]
        public string Nombre { get; set; }


        [Required(ErrorMessage = "Ingreso precio Obligatorio")]
        [Range(0.01, double.MaxValue, ErrorMessage = "El precio debe ser mayor a 0")]
        public double Precio { get; set; }

        [Required(ErrorMessage = "Ingreso de stock Obligatorio")]
        [Range(0, int.MaxValue, ErrorMessage = "El stock no puede ser negativo")]
        public int Stock { get; set; }

        [Required(ErrorMessage = "Ingreso de marca Obligatorio")]
        [MaxLength(20, ErrorMessage = "Máx. 20 caracteres")]
        public string Marca { get; set; }

        // Opcional: URL o ruta de la imagen del producto
        public string? Imagen { get; set; }

        // Verifica si hay stock suficiente para la cantidad pedida (tieneUnidades en el UML)
        public bool TieneUnidades(int cantidad)
        {
            return cantidad > 0 && Stock >= cantidad;
        }

    }
}
