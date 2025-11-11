using Net.Practicas.Usuarios.Domain.Entities;

namespace Net.Practicas.Usuarios.Application.Interfaces.Repositories
{
    public interface IUsuarioRepository
    {
        Task<IEnumerable<UsuarioEntity>> ConsultarRegistrosAsync();
        Task<UsuarioEntity?> ConsultarRegistroPorIdAsync(long id);
        Task<bool> RegistroAsync(UsuarioEntity usuarioEntity);
        Task<bool> ActualizarRegistroAsync(UsuarioEntity usuarioEntity);
    }
}
