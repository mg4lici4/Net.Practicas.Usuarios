using AutoMapper;
using MediatR;
using Net.Practicas.Usuarios.Application.Dtos;
using Net.Practicas.Usuarios.Application.Dtos.Usuario;
using Net.Practicas.Usuarios.Application.Interfaces.Repositories;

namespace Net.Practicas.Usuarios.Application.Features.Usuario.Queries
{
    public class ConsultarUsuarioPorIdHandler : IRequestHandler<ConsultarUsuarioPorIdQuery, ResponseModelDto>
    {
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly IMapper _mapper;
        public ConsultarUsuarioPorIdHandler(IUsuarioRepository usuarioRepository, IMapper mapper)
        {
            _usuarioRepository = usuarioRepository;
            _mapper = mapper;
        }
        public async Task<ResponseModelDto> Handle(ConsultarUsuarioPorIdQuery request, CancellationToken cancellationToken)
        {
            var usuarios = await _usuarioRepository.ConsultarRegistroPorIdAsync(request.Id);
            var usuariosDtos = _mapper.Map<UsuarioDto>(usuarios);
            return new ResponseModelDto(usuariosDtos);
        }
    }
}
