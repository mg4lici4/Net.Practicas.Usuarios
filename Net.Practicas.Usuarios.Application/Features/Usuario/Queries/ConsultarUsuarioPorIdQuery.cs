using MediatR;
using Net.Practicas.Usuarios.Application.Dtos;

namespace Net.Practicas.Usuarios.Application.Features.Usuario.Queries
{
    public class ConsultarUsuarioPorIdQuery : IRequest<ResponseModelDto>
    {
        public required long Id { get; set; }
    }
}
