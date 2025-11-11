using AutoMapper;
using Net.Practicas.Usuarios.Api.Test.Infrastructure;
using Net.Practicas.Usuarios.Application.Common.Profiles;
using Net.Practicas.Usuarios.Application.Dtos.Usuario;
using Net.Practicas.Usuarios.Application.Features.Usuario.Queries;
using Net.Practicas.Usuarios.Infraestructure.Repositories;

namespace Net.Practicas.Usuarios.Api.Test.Application.Features.Usuarios.Queries
{
    public class ConsultarUsuariosQueryTests : BasePruebas
    {
        [Fact]
        public async void ConsularRegistros_Validar_RespuestaConDatos()
        {
            var config = new MapperConfiguration(cfg => cfg.AddProfile(new UsuarioProfile()));
            var mapper = config.CreateMapper();

            var usuarioRepository = new UsuarioRepository(ConstruirContextoUsuarios());

            var query = new ConsultarUsuariosQuery();
            var handler = new ConsultarUsuariosHandler(usuarioRepository, mapper);
            var resultado = await handler.Handle(query, CancellationToken.None);

            Assert.NotNull(resultado);
            var usuarios = (IEnumerable<UsuarioDto>)resultado.Datos;
            Assert.True(usuarios.Any());
        }
    }
}
