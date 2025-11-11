using AutoMapper;
using Net.Practicas.Usuarios.Application.Dtos.Usuario;
using Net.Practicas.Usuarios.Domain.Entities;

namespace Net.Practicas.Usuarios.Application.Common.Profiles
{
    public class UsuarioProfile : Profile
    {
        public UsuarioProfile() 
        {
            CreateMap<RegistrarUsuarioDto, UsuarioEntity>();
            CreateMap<UsuarioEntity, UsuarioDto>();
        }
    }
}
