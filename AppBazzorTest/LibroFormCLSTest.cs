using AppBlazor.Entities;
using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;
using Xunit;
namespace AppBazzorTest
{
    public class LibroFormCLSTest
    {
        private List<ValidationResult> ValidarModelo(object modelo)
        {
            var resultado = new List<ValidationResult>();
            var contexto = new ValidationContext(modelo, null, null);
            Validator.TryValidateObject(modelo, contexto, resultado, true);
            return resultado;
        }
        [Fact]
        public void ValidacionDebeFallarCuanoCamposEstanVacios()
        {
            var libro = new LibroFormCLS();
            var errores = ValidarModelo(libro);

            Assert.Contains(errores, e => e.ErrorMessage!.Contains("El ID del libro es requerido")|| e.ErrorMessage!.Contains("El Id debe ser numero positivo"));

            Assert.Contains(errores, e => e.ErrorMessage!.Contains("El titulo es requerido"));
            Assert.Contains(errores, e => e.ErrorMessage!.Contains("El resumen es requerido"));
        }
        [Fact]
        public void ValidacionDebePasarconDatosCorrectos()
        {
            var Libro = new LibroFormCLS
            {
                IdLibro = 1,
                titulo = "Libro de prueba",
                resumen = "Este es el libro de prueba para probar"
            };
            var errores = ValidarModelo(Libro);

            Assert.Empty(errores);
        }
    }
}