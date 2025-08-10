using System.ComponentModel.DataAnnotations;

namespace Tarea3._1.Models
{
    public class Mascota
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Nombre")]
        public string Nombre { get; set; }

        [Required]
        [Display(Name = "Especie")]
        public string Especie { get; set; }

        [Required]
        [Display(Name = "Edad")]
        public int Edad { get; set; }
    }
}
