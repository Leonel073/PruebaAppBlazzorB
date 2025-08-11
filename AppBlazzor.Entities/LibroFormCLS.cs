using System.ComponentModel.DataAnnotations;

namespace AppBlazzor.Entities
{
    public class LibroFormCLS
    {
        [Required (ErrorMessage = "El ID del libro es requerido")]
        [Range(1, int.MaxValue, ErrorMessage = "El Id debe ser numero positivo")]
        public int IdLibro { get; set; }
        [Required(ErrorMessage = "El titulo es requerido")]
        [MaxLength(100, ErrorMessage = "La longitud maxima del titulo es 100 caracteres")]
        public string titulo { get; set; } = null!;
        [Required(ErrorMessage = "El resumen es requerido")]
        [MinLength(20, ErrorMessage = "La longitud minima del Resumen es 20 caracteres")]
        public string resumen { get; set; } = null!;
    }
}