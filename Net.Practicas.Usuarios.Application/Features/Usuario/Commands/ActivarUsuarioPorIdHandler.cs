using MediatR;
using Net.Practicas.Usuarios.Application.Dtos;
using Net.Practicas.Usuarios.Application.Interfaces.Repositories;

namespace Net.Practicas.Usuarios.Application.Features.Usuario.Commands
{
    public class ActivarUsuarioPorIdHandler : IRequestHandler<ActivarUsuarioPorIdCommand, ResponseModelDto>
    {
        private readonly IUsuarioRepository _usuarioRepository;
        public ActivarUsuarioPorIdHandler(IUsuarioRepository usuarioRepository)
        {
            _usuarioRepository = usuarioRepository;
        }
        public async Task<ResponseModelDto> Handle(ActivarUsuarioPorIdCommand request, CancellationToken cancellationToken)
        {
            var usuario = await _usuarioRepository.ConsultarRegistroPorIdAsync(request.UsuarioIdDto.Id);
            if (usuario is not null)
            {
                usuario.Activo = true;
                usuario.FechaActivacion = DateTime.Now;
                var resultado = await _usuarioRepository.ActualizarRegistroAsync(usuario);
                if (resultado)
                    return new ResponseModelDto();

                return new ResponseModelDto("No se pudo realizar la activación del Usuario.");
            }

            return new ResponseModelDto("Usuario no encontrado mediante el id proporcionado.");
        }
    }
}
