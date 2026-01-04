using System.Threading.Tasks;
using DtaAccess.BsnLogic.Models;

namespace DtaAccess.BsnLogic.Interfaces
{
    public interface IUsuarioService
    {
        Task<Usuario> ValidarUsuarioAsync(string nombreUsuario);
        Task<Usuario> ObtenerPorIdAsync(int idUsuario);
        Task<bool> UsuarioPerteneceARolAsync(int idUsuario, string nombreGrupo);
    }
}
