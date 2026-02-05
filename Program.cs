using System;
using System.Collections.Generic;
using System.Linq;
using LibreriaApp.Application;
using LibreriaApp.Core;

namespace LibreriaApp
{
    class Program
    {
        static LibroService libroService = new LibroService();

        static void Main(string[] args)
        {
            Console.WriteLine("--- Biblioteca de Ejemplos ---");
            Console.WriteLine();

            bool exit = false;
            while (!exit)
            {
                Console.WriteLine("\nSeleccione una opción:");
                Console.WriteLine("1. Mostrar libros de Ciencia Ficción");
                Console.WriteLine("2. Mostrar libros de Octavio Paz");
                Console.WriteLine("3. Mostrar autores colombianos");
                Console.WriteLine("4. Mostrar autores de novelas románticas");
                Console.WriteLine("5. Agregar un nuevo libro");
                Console.WriteLine("6. Salir");
                Console.Write("Opción: ");

                string? option = Console.ReadLine();

                switch (option)
                {
                    case "1":
                        MostrarLibrosSiFi();
                        break;
                    case "2":
                        MostrarLibrosPorAutor("Octavio Paz");
                        break;
                    case "3":
                        MostrarAutoresColombianos();
                        break;
                    case "4":
                        MostrarAutoresNovelasRomanticas();
                        break;
                    case "5":
                        AgregarNuevoLibro();
                        break;
                    case "6":
                        exit = true;
                        Console.WriteLine("Saliendo de la aplicación. ¡Hasta pronto!");
                        break;
                    default:
                        Console.WriteLine("Opción no válida. Intente de nuevo.");
                        break;
                }
                Console.WriteLine("\nPresione cualquier tecla para continuar...");
                Console.ReadKey();
                Console.Clear();
            }
        }

        static void MostrarLibrosSiFi()
        {
            Console.WriteLine("\n--- Libros de Ciencia Ficción ---");
            var librosSiFi = libroService.ObtenerLibrosSiFi();
            if (librosSiFi.Any())
            {
                foreach (var libro in librosSiFi)
                {
                    Console.WriteLine($"- {libro.Nombre} (ISBN: {libro.ISBN}, Año: {libro.AnioPublicacion}, Editorial: {libro.Editorial})");
                    Console.WriteLine($"  Autores: {string.Join(", ", libro.Autores.Select(a => a.Nombre))}");
                }
            }
            else
            {
                Console.WriteLine("No se encontraron libros de Ciencia Ficción.");
            }
        }

        static void MostrarLibrosPorAutor(string autorNombre)
        {
            Console.WriteLine($"\n--- Libros de {autorNombre} ---");
            var librosAutor = libroService.ObtenerLibrosPorAutor(autorNombre);
            if (librosAutor.Any())
            {
                foreach (var libro in librosAutor)
                {
                    Console.WriteLine($"- {libro.Nombre} (ISBN: {libro.ISBN}, Año: {libro.AnioPublicacion}, Editorial: {libro.Editorial}, Género: {libro.Genero})");
                }
            }
            else
            {
                Console.WriteLine($"No se encontraron libros de {autorNombre}.");
            }
        }

        static void MostrarAutoresColombianos()
        {
            Console.WriteLine("\n--- Autores Colombianos ---");
            var autoresColombianos = libroService.ObtenerAutoresColombianos();
            if (autoresColombianos.Any())
            {
                foreach (var autor in autoresColombianos)
                {
                    Console.WriteLine($"- {autor.Nombre} (Nacido en {autor.AnioNacimiento})");
                }
            }
            else
            {
                Console.WriteLine("No se encontraron autores colombianos.");
            }
        }

        static void MostrarAutoresNovelasRomanticas()
        {
            Console.WriteLine("\n--- Autores de Novelas Románticas ---");
            var autoresRomanticos = libroService.ObtenerAutoresNovelasRomanticas();
            if (autoresRomanticos.Any())
            {
                foreach (var autor in autoresRomanticos)
                {
                    Console.WriteLine($"- {autor.Nombre} (País: {autor.PaisOrigen}, Nacido en {autor.AnioNacimiento})");
                }
            }
            else
            {
                Console.WriteLine("No se encontraron autores de novelas románticas.");
            }
        }

        static void AgregarNuevoLibro()
        {
            Console.WriteLine("\n--- Agregar Nuevo Libro ---");

            Console.Write("Nombre del libro: ");
            string nombreLibro = Console.ReadLine() ?? string.Empty;

            Console.Write("ISBN: ");
            string isbn = Console.ReadLine() ?? string.Empty;

            Console.Write("Género: ");
            string genero = Console.ReadLine() ?? string.Empty;

            int anioPublicacion = 0;
            Console.Write("Año de Publicación: ");
            while (!int.TryParse(Console.ReadLine(), out anioPublicacion))
            {
                Console.WriteLine("Año inválido. Por favor, ingrese un número.");
                Console.Write("Año de Publicación: ");
            }

            Console.Write("Editorial: ");
            string editorial = Console.ReadLine() ?? string.Empty;

            List<Autor> autoresLibro = new List<Autor>();
            bool agregarMasAutores = true;
            while (agregarMasAutores)
            {
                Console.WriteLine("\n--- Detalles del Autor ---");
                Console.Write("Nombre del autor: ");
                string nombreAutor = Console.ReadLine() ?? string.Empty;

                Console.Write("País de origen del autor: ");
                string paisOrigenAutor = Console.ReadLine() ?? string.Empty;

                int anioNacimientoAutor = 0;
                Console.Write("Año de nacimiento del autor: ");
                while (!int.TryParse(Console.ReadLine(), out anioNacimientoAutor))
                {
                    Console.WriteLine("Año inválido. Por favor, ingrese un número.");
                    Console.Write("Año de nacimiento del autor: ");
                }
                autoresLibro.Add(new Autor(nombreAutor, paisOrigenAutor, anioNacimientoAutor));

                Console.Write("¿Desea agregar otro autor para este libro? (s/n): ");
                string? respuesta = Console.ReadLine();
                agregarMasAutores = (respuesta?.ToLower() == "s");
            }

            if (!string.IsNullOrWhiteSpace(nombreLibro) && !string.IsNullOrWhiteSpace(isbn) && !string.IsNullOrWhiteSpace(genero) && !string.IsNullOrWhiteSpace(editorial))
            {
                Libro nuevoLibro = new Libro(nombreLibro, isbn, genero, anioPublicacion, editorial, autoresLibro);
                libroService.AgregarLibro(nuevoLibro);
                Console.WriteLine("Libro agregado exitosamente.");
            }
            else
            {
                Console.WriteLine("Error: Todos los campos del libro son obligatorios (excepto los autores, que pueden estar vacíos).");
            }
        }
    }
}
