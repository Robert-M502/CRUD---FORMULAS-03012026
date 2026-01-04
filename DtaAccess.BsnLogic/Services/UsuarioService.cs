using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using DtaAccess.BsnLogic.Models;
using DtaAccess.BsnLogic.Core;
using DtaAccess.BsnLogic.Interfaces;

namespace DtaAccess.BsnLogic.Services
{
    public class UsuarioService : IUsuarioService
    {
        private readonly ApplicationDbContext _db;

        public UsuarioService(ApplicationDbContext db)
        {
            _db = db;
        }
       
        public async Task<Usuario> ValidarUsuarioAsync(string userName)
        {
            return await _db.Usuarios
             .Include(u => u.Rol)
             .FirstOrDefaultAsync(u => u.UserName == userName);
        }

        public async Task<Usuario> ObtenerPorIdAsync(int idUsuario)
        {
            return await _db.Usuarios.Include(u => u.Rol)
                .FirstOrDefaultAsync(u => u.Id == idUsuario);
        }

        public async Task<bool> UsuarioPerteneceARolAsync(int idUsuario, string nombreRol)
        {
            var usuario = await ObtenerPorIdAsync(idUsuario);
            if (usuario == null) return false;

            return usuario.Rol.Nombre == nombreRol;
        }
    }
}
