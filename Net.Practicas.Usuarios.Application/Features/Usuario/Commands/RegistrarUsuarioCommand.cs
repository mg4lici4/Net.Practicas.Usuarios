using MediatR;
using Net.Practicas.Usuarios.Application.Dtos;
using Net.Practicas.Usuarios.Application.Dtos.Usuario;

namespace Net.Practicas.Usuarios.Application.Features.Usuario.Commands
{
    public class RegistrarUsuarioCommand : IRequest<ResponseModelDto>
    {
        public required RegistrarUsuarioDto RegistrarUsuarioDto { get; set; }
    }
}
