using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using RandomUserApp.Models;

namespace RandomUserApp.Services
{
    // Responsabilidad única: obtener y parsear usuarios desde la API (Principio SRP)
    public class RandomUserFetcher : IUserFetcher
    {
        private static readonly HttpClient _httpClient = new HttpClient();
        private const string ApiUrl = "https://randomuser.me/api/";
        private const int MaxReintentos = 3;

        // Limita cuántas solicitudes van a la API al mismo tiempo (máximo 5)
        // Evita que la API nos rechace por exceso de peticiones simultáneas
        private readonly SemaphoreSlim _semaforo = new SemaphoreSlim(3);

        // Contador compartido entre tareas (acceso seguro con Interlocked)
        private int _completados;

        // Objeto para sincronizar escrituras en consola entre hilos
        private readonly object _consoleLock = new object();

        // Lanza N solicitudes concurrentes y espera que todas terminen
        public async Task<List<User>> ObtenerUsuariosAsync(int cantidad)
        {
            _completados = 0;

            // PUNTO 2: Todas las tareas se crean al mismo tiempo (concurrencia real)
            Console.WriteLine("  [Async] Lanzando todas las solicitudes de forma concurrente...");

            var tareas = new List<Task<User>>();

            for (int i = 0; i < cantidad; i++)
            {
                tareas.Add(ObtenerUnUsuarioAsync(cantidad));
            }

            // Task.WhenAll: todas las tareas corren en paralelo, no una por una
            User[] resultados = await Task.WhenAll(tareas);

            Console.WriteLine(); // salto de línea tras el indicador de progreso
            return new List<User>(resultados);
        }

        // Obtiene un solo usuario con lógica de reintentos ante fallos
        private async Task<User> ObtenerUnUsuarioAsync(int total)
        {
            // El semáforo permite máximo 5 solicitudes simultáneas a la API
            await _semaforo.WaitAsync();

            try
            {
                for (int intento = 1; intento <= MaxReintentos; intento++)
                {
                    try
                    {
                        HttpResponseMessage respuesta = await _httpClient.GetAsync(ApiUrl);
                        respuesta.EnsureSuccessStatusCode();

                        string json = await respuesta.Content.ReadAsStringAsync();
                        User usuario = ParsearUsuario(json);

                        // PUNTO 4: Actualizar progreso de forma segura entre hilos
                        int actual = Interlocked.Increment(ref _completados);

                        lock (_consoleLock)
                        {
                            Console.Write($"\r  → Progreso: {actual}/{total} usuario(s) obtenido(s)...  ");
                        }

                        return usuario;
                    }
                    catch (Exception ex)
                    {
                        // PUNTO 5: Manejo de errores con reintento automático
                        if (intento == MaxReintentos)
                        {
                            throw new Exception($"Fallo tras {MaxReintentos} intentos: {ex.Message}");
                        }

                        lock (_consoleLock)
                        {
                            Console.WriteLine($"\n  [Reintento {intento}/{MaxReintentos - 1}] Error detectado, reintentando en {intento}s...");
                        }

                        await Task.Delay(1000 * intento);
                    }
                }
            }
            finally
            {
                // Siempre liberar el semáforo aunque haya error
                _semaforo.Release();
            }

            throw new Exception("No se pudo obtener el usuario.");
        }

        // Extrae los campos necesarios del JSON que devuelve la API
        private User ParsearUsuario(string json)
        {
            using JsonDocument doc = JsonDocument.Parse(json);

            // Validar que la API devolvió al menos un resultado
            JsonElement results = doc.RootElement.GetProperty("results");
            if (results.GetArrayLength() == 0)
                throw new Exception("La API devolvió una respuesta vacía.");

            JsonElement resultado = results[0];

            string nombre = resultado.GetProperty("name").GetProperty("first").GetString() ?? "";
            string apellido = resultado.GetProperty("name").GetProperty("last").GetString() ?? "";
            string genero = resultado.GetProperty("gender").GetString() ?? "";
            string email = resultado.GetProperty("email").GetString() ?? "";
            string pais = resultado.GetProperty("location").GetProperty("country").GetString() ?? "";

            return new User
            {
                NombreCompleto = $"{nombre} {apellido}",
                Genero = genero == "male" ? "Masculino" : "Femenino",
                Email = email,
                Pais = pais
            };
        }
    }
}