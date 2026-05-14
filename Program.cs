using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using RandomUserApp.Helpers;
using RandomUserApp.Models;
using RandomUserApp.Services;

namespace RandomUserApp
{
    class Program
    {
        static async Task Main(string[] args)
        {
            // Dependemos de la interfaz, no de la clase concreta (Principio DIP)
            IUserFetcher fetcher = new RandomUserFetcher();

            Console.WriteLine("╔══════════════════════════════════╗");
            Console.WriteLine("║     Random User Generator App    ║");
            Console.WriteLine("╚══════════════════════════════════╝");
            Console.WriteLine();

            bool continuar = true;

            while (continuar)
            {
                int cantidad = SolicitarCantidad();

                Console.WriteLine($"\nBuscando {cantidad} usuario(s) de forma asíncrona...\n");

                try
                {
                    List<User> usuarios = await fetcher.ObtenerUsuariosAsync(cantidad);
                    UserPrinter.MostrarUsuarios(usuarios);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\n[Error] No se pudo completar la solicitud: {ex.Message}");
                }

                continuar = PreguntarSiContinua();
            }

            Console.WriteLine("\n¡Hasta luego!\n");
        }

        // Solicita y valida la cantidad de usuarios deseada
        private static int SolicitarCantidad()
        {
            int cantidad = 0;

            while (cantidad <= 0)
            {
                Console.Write("¿Cuántos usuarios aleatorios desea obtener? ");
                string input = Console.ReadLine() ?? "";

                if (!int.TryParse(input, out cantidad) || cantidad <= 0)
                {
                    Console.WriteLine("  ⚠  Ingrese un número entero mayor a 0.\n");
                    cantidad = 0;
                }
            }

            return cantidad;
        }

        // Aqui lo que hace es que pregunta si el usuario quiere o desea realizar otra búsqueda
        private static bool PreguntarSiContinua()
        {
            Console.Write("\n¿Desea buscar más usuarios? (s/n): ");
            string respuesta = Console.ReadLine()?.Trim().ToLower() ?? "n";
            return respuesta == "s";
        }
    }
}