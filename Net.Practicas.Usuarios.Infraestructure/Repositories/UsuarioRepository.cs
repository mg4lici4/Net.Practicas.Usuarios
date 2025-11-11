using Microsoft.EntityFrameworkCore;
using Net.Practicas.Usuarios.Application.Interfaces.Repositories;
using Net.Practicas.Usuarios.Domain.Entities;
using Net.Practicas.Usuarios.Domain.Exceptions;
using Net.Practicas.Usuarios.Infraestructure.Persistence;

namespace Net.Practicas.Usuarios.Infraestructure.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly UsuarioDbContext _usuarioDbContext;

        public UsuarioRepository(UsuarioDbContext usuarioDbContext)
        {
            _usuarioDbContext = usuarioDbContext;
        }
        public async Task<bool> ActualizarRegistroAsync(UsuarioEntity usuarioEntity)
        {
            usuarioEntity.FechaModificacion = DateTime.Now;
            _usuarioDbContext.Usuarios.Entry(usuarioEntity).State = EntityState.Modified;
            var result = await _usuarioDbContext.SaveChangesAsync();
            return result > 0;
        }

        public async Task<UsuarioEntity?> ConsultarRegistroPorIdAsync(long id)
        {
            var usuario = await _usuarioDbContext.Usuarios.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id);
            return usuario;
        }

        public async Task<IEnumerable<UsuarioEntity>> ConsultarRegistrosAsync()
        {
            var usuarios = await _usuarioDbContext.Usuarios.AsNoTracking().ToListAsync();
            return usuarios;
        }

        public async Task<bool> RegistroAsync(UsuarioEntity usuarioEntity)
        {
            try
            {
                await _usuarioDbContext.AddAsync(usuarioEntity);
                var resultado = await _usuarioDbContext.SaveChangesAsync();
                return resultado > 0;
            }
            catch (DbUpdateException ex)
            {
                string[] duplicateMessages = {
                    "UNIQUE constraint failed",
                    "Cannot insert duplicate key row"
                };

                if (duplicateMessages.Any(m => ex.InnerException?.Message?.Contains(m) == true))
                {
                    throw new NombreNotUniqueException("El nombre del usuario ya se encuentra asociado a un registro.", ex.InnerException!);
                }

                throw;
            }
            
        }
    }
}
