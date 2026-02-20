using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace BibliotecaUniversitaria
{
    // === Estado del préstamo ===
    public enum EstadoPrestamo
    {
        Disponible = 0,
        Prestado = 1
    }

    public abstract class MaterialBiblioteca
    {
        public string Titulo { get; private set; }
        public string Autor  { get; private set; }

        public string Codigo { get; }

        public EstadoPrestamo Estado { get; private set; } = EstadoPrestamo.Disponible;

        public DateTime? FechaPrestamo   { get; private set; }
        public DateTime? FechaCompromiso { get; private set; }

        public abstract int DiasMaximoPrestamo { get; }

        protected MaterialBiblioteca(string titulo, string autor)
        {
            if (string.IsNullOrWhiteSpace(titulo))
                throw new ArgumentException("El título es obligatorio.", nameof(titulo));
            if (string.IsNullOrWhiteSpace(autor))
                throw new ArgumentException("El autor es obligatorio.", nameof(autor));

            Titulo = titulo.Trim();
            Autor  = autor.Trim();
            Codigo = GenerarCodigoAleatorio(8); 
        }

        // Método: Prestar material 
        public virtual void Prestar(DateTime fechaPrestamo)
        {
            if (Estado == EstadoPrestamo.Prestado)
                throw new InvalidOperationException("El material ya está prestado.");

            Estado          = EstadoPrestamo.Prestado;
            FechaPrestamo   = fechaPrestamo.Date;
            FechaCompromiso = FechaPrestamo.Value.AddDays(DiasMaximoPrestamo);
        }

        // Método: Devolver material
        public virtual void Devolver()
        {
            if (Estado == EstadoPrestamo.Disponible)
                throw new InvalidOperationException("El material no está prestado.");

            Estado          = EstadoPrestamo.Disponible;
            FechaPrestamo   = null;
            FechaCompromiso = null;
        }

        // Método: Mostrar información general
        public virtual void MostrarInformacionGeneral()
        {
            Console.WriteLine("--------------------------------------------------");
            Console.WriteLine($"Código : {Codigo}");
            Console.WriteLine($"Título : {Titulo}");
            Console.WriteLine($"Autor  : {Autor}");
            Console.WriteLine($"Estado : {Estado}");
            Console.WriteLine($"Máx. días de préstamo: {DiasMaximoPrestamo}");
            if (Estado == EstadoPrestamo.Prestado)
            {
                Console.WriteLine($"Prestado el: {FechaPrestamo:yyyy-MM-dd}");
                Console.WriteLine($"Fecha compromiso: {FechaCompromiso:yyyy-MM-dd}");
            }
        }

        // Generador de código alfanumérico
        protected static string GenerarCodigoAleatorio(int longitud)
        {
            const string caracteres = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

            var bytes = new byte[longitud];
            RandomNumberGenerator.Fill(bytes);

            var sb = new StringBuilder(longitud);
            for (int i = 0; i < longitud; i++)
            {
                sb.Append(caracteres[bytes[i] % caracteres.Length]);
            }
            return sb.ToString();
        }
    }

    // === Clase derivada: Libro Físico 
    public sealed class LibroFisico : MaterialBiblioteca
    {
        public int NumeroEjemplar { get; }

        public override int DiasMaximoPrestamo => 7;

        public LibroFisico(string titulo, string autor, int numeroEjemplar)
            : base(titulo, autor)
        {
            if (numeroEjemplar <= 0)
                throw new ArgumentOutOfRangeException(nameof(numeroEjemplar), "El número de ejemplar debe ser mayor que cero.");
            NumeroEjemplar = numeroEjemplar;
        }

        public override void MostrarInformacionGeneral()
        {
            base.MostrarInformacionGeneral();
            Console.WriteLine("Tipo   : Libro Físico");
            Console.WriteLine($"Ejemplar N°: {NumeroEjemplar}");
        }
    }

    // === Clase derivada: Libro Digital
    public sealed class LibroDigital : MaterialBiblioteca
    {
        public double TamanoMB { get; }

        public override int DiasMaximoPrestamo => 3;

        public LibroDigital(string titulo, string autor, double tamanoMB)
            : base(titulo, autor)
        {
            if (tamanoMB <= 0)
                throw new ArgumentOutOfRangeException(nameof(tamanoMB), "El tamaño en MB debe ser mayor que cero.");
            TamanoMB = tamanoMB;
        }

        public override void MostrarInformacionGeneral()
        {
            base.MostrarInformacionGeneral();
            Console.WriteLine("Tipo   : Libro Digital");
            Console.WriteLine($"Tamaño : {TamanoMB} MB");
        }
    }

    // === Aplicación de consola
    public static class Program
    {
        private static readonly List<MaterialBiblioteca> _catalogo = new();

        public static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            while (true)
            {
                Console.Clear();
                MostrarMenu();
                Console.Write("\nSeleccione una opción: ");
                var opcion = Console.ReadLine();

                try
                {
                    switch (opcion)
                    {
                        case "1":
                            RegistrarLibroFisico();
                            break;
                        case "2":
                            RegistrarLibroDigital();
                            break;
                        case "3":
                            ListarMateriales();
                            break;
                        case "4":
                            PrestarMaterial();
                            break;
                        case "5":
                            DevolverMaterial();
                            break;
                        case "6":
                            ConsultarMaterialPorCodigo();
                            break;
                        case "7":
                            VerStockSimple();
                            break;
                        case "0":
                            Console.WriteLine("Gracias por haber utilizado el programa :)");
                            return;
                        default:
                            Console.WriteLine("Opción no válida.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\n Ocurrió un error: {ex.Message}");
                }

                Pausa();
            }
        }

        private static void MostrarMenu()
        {
            Console.WriteLine("===============================================");
            Console.WriteLine("   Biblioteca Universitaria ING ");
            Console.WriteLine("===============================================");
            Console.WriteLine("1) Registrar Libro Físico");
            Console.WriteLine("2) Registrar Libro Digital");
            Console.WriteLine("3) Listar todos los materiales");
            Console.WriteLine("4) Prestar un material");
            Console.WriteLine("5) Devolver un material");
            Console.WriteLine("6) Consultar material por código");
            Console.WriteLine("7) Ver stock (título, tipo y disponibilidad)");
            Console.WriteLine("0) Salir");
        }

        // === Opción 1: Registrar Libro Físico ===
        private static void RegistrarLibroFisico()
        {
            Console.WriteLine("\n--- Registrar Libro Físico ---");
            var titulo   = LeerTextoNoVacio("Título: ");
            var autor    = LeerTextoNoVacio("Autor: ");
            var ejemplar = LeerEntero("Número de ejemplar: ", minimo: 1);

            var libro = new LibroFisico(titulo, autor, ejemplar);
            _catalogo.Add(libro);

            Console.WriteLine($"\n Libro Físico registrado con código: {libro.Codigo}");
        }

        // === Opción 2: Registrar Libro Digital ===
        private static void RegistrarLibroDigital()
        {
            Console.WriteLine("\n--- Registrar Libro Digital ---");
            var titulo = LeerTextoNoVacio("Título: ");
            var autor  = LeerTextoNoVacio("Autor: ");
            var tamano = LeerDouble("Tamaño del archivo (MB): ", minimo: 0.01);

            var ebook = new LibroDigital(titulo, autor, tamano);
            _catalogo.Add(ebook);

            Console.WriteLine($"\n Libro Digital registrado con código: {ebook.Codigo}");
        }

        // === Opción 3: Listar todos ===
        private static void ListarMateriales()
        {
            Console.WriteLine("\n--- Catálogo de Materiales ---");
            if (_catalogo.Count == 0)
            {
                Console.WriteLine("No hay materiales registrados.");
                return;
            }

            foreach (var m in _catalogo)
            {
                m.MostrarInformacionGeneral();
            }
        }

        // === Opción 4: Prestar ===
        private static void PrestarMaterial()
        {
            Console.WriteLine("\n--- Prestar Material ---");
            var codigo = LeerTextoNoVacio("Ingrese código del material: ").ToUpperInvariant();

            var material = BuscarPorCodigo(codigo);
            if (material is null)
            {
                Console.WriteLine("No se encontró un material con ese código.");
                return;
            }

            if (material.Estado == EstadoPrestamo.Prestado)
            {
                Console.WriteLine("El material ya está prestado.");
                return;
            }

            var fechaStr = LeerTextoNoVacio("Fecha de préstamo (YYYY-MM-DD) [Enter para hoy]: ", permitirVacio: true);
            var fecha = string.IsNullOrWhiteSpace(fechaStr) ? DateTime.Today : DateTime.Parse(fechaStr).Date;

            material.Prestar(fecha);
            Console.WriteLine($" Material prestado. Fecha compromiso: {material.FechaCompromiso:yyyy-MM-dd}");
        }

        // === Opción 5: Devolver ===
        private static void DevolverMaterial()
        {
            Console.WriteLine("\n--- Devolver Material ---");
            var codigo = LeerTextoNoVacio("Ingrese código del material: ").ToUpperInvariant();

            var material = BuscarPorCodigo(codigo);
            if (material is null)
            {
                Console.WriteLine("No se encontró un material con ese código.");
                return;
            }

            if (material.Estado == EstadoPrestamo.Disponible)
            {
                Console.WriteLine("El material no está prestado.");
                return;
            }

            material.Devolver();
            Console.WriteLine(" Material devuelto y marcado como disponible.");
        }

        // === Opción 6: Consultar por código ===
        private static void ConsultarMaterialPorCodigo()
        {
            Console.WriteLine("\n--- Consultar Material ---");
            var codigo = LeerTextoNoVacio("Ingrese código del material: ").ToUpperInvariant();
            var material = BuscarPorCodigo(codigo);
            if (material is null)
            {
                Console.WriteLine("No se encontró un material con ese código.");
                return;
            }
            material.MostrarInformacionGeneral();
        }

        // === Opción 7: Stock ===
        private static void VerStockSimple()
        {
            Console.WriteLine("\n--- Materiales: Título, Tipo y Disponibilidad ---");

            if (_catalogo.Count == 0)
            {
                Console.WriteLine("No hay materiales registrados.");
                return;
            }

            Console.WriteLine("{0,-40} {1,-10} {2}", "Título", "Tipo", "En stock");
            Console.WriteLine(new string('-', 65));

            for (int i = 0; i < _catalogo.Count; i++)
            {
                var m = _catalogo[i];
                string tipo = m switch
                {
                    LibroFisico  => "Físico",
                    LibroDigital => "Digital",
                    _            => "Otro"
                };
                string enStock = (m.Estado == EstadoPrestamo.Disponible) ? "Sí" : "No";
                string titulo  = m.Titulo;
                if (titulo.Length > 40) titulo = titulo[..37] + "...";
                Console.WriteLine("{0,-40} {1,-10} {2}", titulo, tipo, enStock);
            }
        }

        // === Utilidades de entrada ===
        private static string LeerTextoNoVacio(string prompt, bool permitirVacio = false)
        {
            while (true)
            {
                Console.Write(prompt);
                var input = Console.ReadLine();
                if (permitirVacio && string.IsNullOrWhiteSpace(input)) return string.Empty;
                if (!string.IsNullOrWhiteSpace(input)) return input!.Trim();
                Console.WriteLine("El valor no puede estar vacío.");
            }
        }

        private static int LeerEntero(string prompt, int? minimo = null, int? maximo = null)
        {
            while (true)
            {
                Console.Write(prompt);
                var input = Console.ReadLine();
                if (int.TryParse(input, out int valor))
                {
                    if (minimo.HasValue && valor < minimo.Value)
                    {
                        Console.WriteLine($"El valor debe ser ≥ {minimo.Value}.");
                        continue;
                    }
                    if (maximo.HasValue && valor > maximo.Value)
                    {
                        Console.WriteLine($"El valor debe ser ≤ {maximo.Value}.");
                        continue;
                    }
                    return valor;
                }
                Console.WriteLine("Ingrese un número entero válido.");
            }
        }

        private static double LeerDouble(string prompt, double? minimo = null, double? maximo = null)
        {
            while (true)
            {
                Console.Write(prompt);
                var input = Console.ReadLine();
                if (double.TryParse(input, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out double valor))
                {
                    if (minimo.HasValue && valor < minimo.Value)
                    {
                        Console.WriteLine($"El valor debe ser ≥ {minimo.Value}.");
                        continue;
                    }
                    if (maximo.HasValue && valor > maximo.Value)
                    {
                        Console.WriteLine($"El valor debe ser ≤ {maximo.Value}.");
                        continue;
                    }
                    return valor;
                }
                Console.WriteLine("Ingrese un número válido (use punto como separador decimal, ej. 12.5).");
            }
        }

        private static MaterialBiblioteca? BuscarPorCodigo(string codigo)
        {
            foreach (var m in _catalogo)
            {
                if (string.Equals(m.Codigo, codigo, StringComparison.OrdinalIgnoreCase))
                    return m;
            }
            return null;
        }

        private static void Pausa()
        {
            Console.WriteLine("\nPresione cualquier tecla para continuar...");
            Console.ReadKey();
        }
    }
}
