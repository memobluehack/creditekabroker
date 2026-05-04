using Broker.Models;
using System.Threading.Tasks;

namespace Broker.DataAccess.Interfaces
{
    public interface IUsuariosData
    {
        Task<int> GetUsuarioByEmail(string email);
        Task<Usuario> GetUserByLogin(Usuario model);
        Task<Usuario> GetUserById(int id);
        Task<int> AddNuevoUsuario(Usuario model);
        Task<int> PutPassword(Usuario model);
        Task<int> GetUsuarioByRFC(string rfc);
        Task<Usuario> GetClienteById(int clienteId);
        Task<string> PutActivaUsuario(string clave, string claveDos);
    }
}
