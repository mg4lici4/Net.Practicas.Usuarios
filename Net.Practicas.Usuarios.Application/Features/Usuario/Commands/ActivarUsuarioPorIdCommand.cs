using MediatR;
using Net.Practicas.Usuarios.Application.Dtos;
using Net.Practicas.Usuarios.Application.Dtos.Usuario;

namespace Net.Practicas.Usuarios.Application.Features.Usuario.Commands
{
    public class ActivarUsuarioPorIdCommand : IRequest<ResponseModelDto>
    {
        public required UsuarioIdDto UsuarioIdDto { get; set; }
    }
}
