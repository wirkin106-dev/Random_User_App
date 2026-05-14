using System.Collections.Generic;
using System.Threading.Tasks;
using RandomUserApp.Models;

namespace RandomUserApp.Services
{
    // Contrato que cualquier servicio de usuarios debe cumplir (Principio DIP)
    // Esto permite cambiar la fuente de datos sin tocar Program.cs
    public interface IUserFetcher
    {
        Task<List<User>> ObtenerUsuariosAsync(int cantidad);
    }
}