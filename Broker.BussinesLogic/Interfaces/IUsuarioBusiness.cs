using Broker.Models;
using System.Threading.Tasks;

namespace Broker.BusinessLogic.Interfaces
{
    public interface IUsuarioBusiness
    {
        Task<bool> ActivaUsuario(string clave);
        Task<Usuario> Agregar(Usuario usuario);
        Task<bool> CambiarContrasena(Usuario usuario);
        Task<Usuario> ObtenerAsync(int id);
        Task<bool> ValidarContrasena(Usuario usuario);
        Task<(bool resultado, Usuario usuario)> ValidarDatosLogin(Usuario datosLoginUsuario);
    }
}
