using System;
using System.Collections.Generic;
using RandomUserApp.Models;

namespace RandomUserApp.Helpers
{
    // Responsabilidad única: mostrar la información de usuarios en consola (Principio SRP)
    public static class UserPrinter
    {
        private const int AnchoSeparador = 42;

        public static void MostrarUsuarios(List<User> usuarios)
        {
            Console.WriteLine(new string('─', AnchoSeparador));
            Console.WriteLine($"  {usuarios.Count} usuario(s) encontrado(s)");
            Console.WriteLine(new string('─', AnchoSeparador));

            for (int i = 0; i < usuarios.Count; i++)
            {
                User u = usuarios[i];

                Console.WriteLine($"\n  Usuario #{i + 1}");
                Console.WriteLine($"  Nombre  : {u.NombreCompleto}");
                Console.WriteLine($"  Género  : {u.Genero}");
                Console.WriteLine($"  Email   : {u.Email}");
                Console.WriteLine($"  País    : {u.Pais}");
                Console.WriteLine(new string('─', AnchoSeparador));
            }
        }
    }
}