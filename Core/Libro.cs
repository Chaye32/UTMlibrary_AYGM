using System.Collections.Generic;

namespace LibreriaApp.Core
{
    public class Libro
    {
        public string Nombre { get; set; }
        public string ISBN { get; set; }
        public string Genero { get; set; }
        public int AnioPublicacion { get; set; }
        public string Editorial { get; set; }
        public List<Autor> Autores { get; set; }

        public Libro(string nombre, string isbn, string genero, int anioPublicacion, string editorial, List<Autor> autores)
        {
            Nombre = nombre;
            ISBN = isbn;
            Genero = genero;
            AnioPublicacion = anioPublicacion;
            Editorial = editorial;
            Autores = autores ?? new List<Autor>();
        }
    }
}