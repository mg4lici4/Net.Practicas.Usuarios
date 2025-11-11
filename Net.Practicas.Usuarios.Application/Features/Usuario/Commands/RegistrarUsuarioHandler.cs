using AutoMapper;
using MediatR;
using Net.Practicas.Usuarios.Application.Dtos;
using Net.Practicas.Usuarios.Application.Interfaces.Repositories;
using Net.Practicas.Usuarios.Application.Interfaces.Security;
using Net.Practicas.Usuarios.Domain.Entities;

namespace Net.Practicas.Usuarios.Application.Features.Usuario.Commands
{
    public class RegistrarUsuarioHandler : IRequestHandler<RegistrarUsuarioCommand, ResponseModelDto>
    {
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly IPasswordHasherSecurity _passwordHasherSecurity;
        private readonly IMapper _mapper;
        public RegistrarUsuarioHandler(IUsuarioRepository usuarioRepository, IPasswordHasherSecurity passwordHasherSecurity, IMapper mapper)
        {
            _usuarioRepository = usuarioRepository;
            _passwordHasherSecurity = passwordHasherSecurity;
            _mapper = mapper;
        }
        public async Task<ResponseModelDto> Handle(RegistrarUsuarioCommand request, CancellationToken cancellationToken)
        {
            var usuarioEntity = _mapper.Map<UsuarioEntity>(request.RegistrarUsuarioDto);
            usuarioEntity.FechaActivacion = null;
            usuarioEntity.FechaBloqueo = null;
            usuarioEntity.FechaModificacion = null;
            usuarioEntity.FechaUltimoIntento = null;
            usuarioEntity.FechaCreacion = DateTime.Now;
            usuarioEntity.Activo = false;
            usuarioEntity.Bloqueo = false;
            usuarioEntity.IntentosFallidos = 0;
            usuarioEntity.Contrasenia = _passwordHasherSecurity.Generar(request.RegistrarUsuarioDto.Contrasenia);

            var usuarioRegistrado = await _usuarioRepository.RegistroAsync(usuarioEntity);
            return new ResponseModelDto();
        }
    }
}
