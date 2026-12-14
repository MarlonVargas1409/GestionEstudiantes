using System.Globalization;
using GestionEstudiantes.Models;

namespace GestionEstudiantes.Utils
{
    /// <summary>
    /// Métodos auxiliares para leer datos del teclado de forma segura
    /// (reintenta hasta que el usuario escriba un valor válido) y para
    /// mostrar mensajes con formato.
    /// </summary>
    public static class ConsoleHelper
    {
        /// <summary>Lee un texto no vacío.</summary>
        public static string LeerTexto(string mensaje)
        {
            while (true)
            {
                Console.Write($"{mensaje}: ");
                string? entrada = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(entrada))
                    return entrada.Trim();

                MostrarError("El valor no puede estar vacío.");
            }
        }

        /// <summary>Lee un número entero dentro de un rango.</summary>
        public static int LeerEntero(string mensaje, int min, int max)
        {
            while (true)
            {
                Console.Write($"{mensaje}: ");
                if (int.TryParse(Console.ReadLine(), out int valor) && valor >= min && valor <= max)
                    return valor;

                MostrarError($"Debe escribir un número entero entre {min} y {max}.");
            }
        }

        /// <summary>Lee un número decimal dentro de un rango (acepta punto o coma).</summary>
        public static double LeerDecimal(string mensaje, double min, double max)
        {
            while (true)
            {
                Console.Write($"{mensaje}: ");
                string entrada = (Console.ReadLine() ?? string.Empty).Replace(',', '.');
                if (double.TryParse(entrada, NumberStyles.Float, CultureInfo.InvariantCulture, out double valor)
                    && valor >= min && valor <= max)
                    return valor;

                MostrarError($"Debe escribir un número entre {min} y {max}.");
            }
        }

        /// <summary>Muestra el resultado de una operación en verde (éxito) o rojo (error).</summary>
        public static void MostrarResultado(OperationResult resultado)
        {
            if (resultado.Success)
                MostrarExito(resultado.Message);
            else
                MostrarError(resultado.Message);
        }

        public static void MostrarExito(string mensaje) => Escribir($"✔ {mensaje}", ConsoleColor.Green);

        public static void MostrarError(string mensaje) => Escribir($"✖ {mensaje}", ConsoleColor.Red);

        public static void MostrarTitulo(string titulo)
        {
            Console.WriteLine();
            Escribir($"===== {titulo.ToUpper()} =====", ConsoleColor.Cyan);
        }

        public static void Pausa()
        {
            Console.WriteLine();
            Console.Write("Presione ENTER para continuar...");
            Console.ReadLine();
        }

        private static void Escribir(string mensaje, ConsoleColor color)
        {
            var anterior = Console.ForegroundColor;
            Console.ForegroundColor = color;
            Console.WriteLine(mensaje);
            Console.ForegroundColor = anterior;
        }
    }
}
