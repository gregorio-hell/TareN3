using System.ComponentModel.DataAnnotations;

namespace Tarea3._1.Models
{
    public class ProductoMascota
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Nombre del producto")]
        public string Nombre { get; set; }

        [Required]
        [Display(Name = "Descripción")]
        public string Descripcion { get; set; }

        [Required]
        [Display(Name = "Precio")]
        public decimal Precio { get; set; }
    }
}
