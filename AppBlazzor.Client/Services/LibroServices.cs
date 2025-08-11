using AppBlazzor.Entities;
using Microsoft.AspNetCore.Components;

namespace AppBlazzor.Client.Services

{
    public class LibroServices
    {
        private List<LibroListCLS> lista;

        public LibroServices()
        {
            lista = new List<LibroListCLS>();
            lista.Add(new LibroListCLS { idLibro = 1, titulo = "Libro 1" });
            lista.Add(new LibroListCLS { idLibro = 2, titulo = "Libro 2" });
        }
        public List<LibroListCLS>listarLibros()
        {
            return lista;
        }
        public void eliminarLibro(int idlibro)
        {
            var listaQueda = lista.Where(p => p.idLibro != idlibro).ToList();
            lista = listaQueda;
            
        }
        public LibroListCLS recuperarLibroPorId(int idLibro)
        {
            var obj = lista.Where(p => p.idLibro == idLibro).FirstOrDefault();
            if(obj != null)
            {
                return new LibroListCLS { idLibro = obj.idLibro, titulo = obj.titulo, resumen = "Resumen" };
            }
            else
            {
                return new LibroListCLS();
            }
        }
        public void guardarLibro(LibroFormCLS oLibroFormCLS)
        {
            lista.Add(new LibroListCLS { idLibro =  oLibroFormCLS.IdLibro,titulo = oLibroFormCLS.titulo});
        }
    }
}
