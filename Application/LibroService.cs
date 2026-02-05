using System;
using System.Collections.Generic;
using System.Linq;
using LibreriaApp.Core;

namespace LibreriaApp.Application
{
    public class LibroService
    {
        private List<Libro> _libros;
        private List<Autor> _autores;

        public LibroService()
        {
            _libros = new List<Libro>();
            _autores = new List<Autor>();
            SeedData(); // Populate with some initial data
        }

        private void SeedData()
        {
            // Autores
            var octavioPaz = new Autor("Octavio Paz", "México", 1914);
            var gabrielGarciaMarquez = new Autor("Gabriel García Márquez", "Colombia", 1927);
            var isabelAllende = new Autor("Isabel Allende", "Chile", 1942);
            var julioCortazar = new Autor("Julio Cortázar", "Argentina", 1914);
            var stephenKing = new Autor("Stephen King", "USA", 1947);
            var julesVerne = new Autor("Julio Verne", "Francia", 1828);
            var maryShelley = new Autor("Mary Shelley", "Reino Unido", 1797);
            var janeAusten = new Autor("Jane Austen", "Reino Unido", 1775);

            _autores.AddRange(new[] { octavioPaz, gabrielGarciaMarquez, isabelAllende, julioCortazar, stephenKing, julesVerne, maryShelley, janeAusten });

            // Libros
            _libros.Add(new Libro("Cien años de soledad", "978-0307474278", "Realismo mágico", 1967, "Editorial Sudamericana", new List<Autor> { gabrielGarciaMarquez }));
            _libros.Add(new Libro("El laberinto de la soledad", "978-0802135671", "Ensayo", 1950, "Fondo de Cultura Económica", new List<Autor> { octavioPaz }));
            _libros.Add(new Libro("Crónica de una muerte anunciada", "978-0307472229", "Novela", 1981, "La Oveja Negra", new List<Autor> { gabrielGarciaMarquez }));
            _libros.Add(new Libro("La casa de los espíritus", "978-0345307831", "Realismo mágico", 1982, "Plaza & Janés", new List<Autor> { isabelAllende }));
            _libros.Add(new Libro("Rayuela", "978-8437604911", "Novela", 1963, "Editorial Sudamericana", new List<Autor> { julioCortazar }));
            _libros.Add(new Libro("It", "978-0451169518", "Terror", 1986, "Viking Press", new List<Autor> { stephenKing }));
            _libros.Add(new Libro("Veinte mil leguas de viaje submarino", "978-0140449551", "Ciencia ficción", 1870, "Hetzel", new List<Autor> { julesVerne }));
            _libros.Add(new Libro("Frankenstein", "978-0486282114", "Ciencia ficción", 1818, "Lackington, Hughes, Harding, Mavor & Jones", new List<Autor> { maryShelley }));
            _libros.Add(new Libro("Orgullo y prejuicio", "978-0141439518", "Novela romántica", 1813, "T. Egerton, Whitehall", new List<Autor> { janeAusten }));
        }

        public void AgregarLibro(Libro nuevoLibro)
        {
            if (nuevoLibro == null)
            {
                throw new ArgumentNullException(nameof(nuevoLibro));
            }
            _libros.Add(nuevoLibro);
            // Optionally, add new authors to _autores if they are not already present
            foreach (var autor in nuevoLibro.Autores)
            {
                if (!_autores.Any(a => a.Nombre == autor.Nombre && a.PaisOrigen == autor.PaisOrigen))
                {
                    _autores.Add(autor);
                }
            }
            Console.WriteLine($"Libro '{nuevoLibro.Nombre}' agregado correctamente.");
        }

        public List<Libro> ObtenerLibrosSiFi()
        {
            return _libros.Where(l => l.Genero.Contains("Ciencia ficción", StringComparison.OrdinalIgnoreCase)).ToList();
        }

        public List<Libro> ObtenerLibrosPorAutor(string autorNombre)
        {
            return _libros.Where(l => l.Autores.Any(a => a.Nombre.Contains(autorNombre, StringComparison.OrdinalIgnoreCase))).ToList();
        }

        public List<Autor> ObtenerAutoresColombianos()
        {
            return _autores.Where(a => a.PaisOrigen.Contains("Colombia", StringComparison.OrdinalIgnoreCase)).ToList();
        }

        public List<Autor> ObtenerAutoresNovelasRomanticas()
        {
            // Find books with "Novela romántica" genre, then extract their authors
            var librosRomanticos = _libros.Where(l => l.Genero.Contains("Novela romántica", StringComparison.OrdinalIgnoreCase)).ToList();
            var autoresRomanticos = new List<Autor>();
            foreach (var libro in librosRomanticos)
            {
                foreach (var autor in libro.Autores)
                {
                    if (!autoresRomanticos.Any(a => a.Nombre == autor.Nombre))
                    {
                        autoresRomanticos.Add(autor);
                    }
                }
            }
            return autoresRomanticos;
        }
    }
}