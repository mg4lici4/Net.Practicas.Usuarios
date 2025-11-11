using AutoMapper;
using Net.Practicas.Usuarios.Api.Test.Infrastructure;
using Net.Practicas.Usuarios.Application.Common.Profiles;
using Net.Practicas.Usuarios.Application.Dtos.Usuario;
using Net.Practicas.Usuarios.Application.Features.Usuario.Queries;
using Net.Practicas.Usuarios.Infraestructure.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Net.Practicas.Usuarios.Api.Test.Application.Features.Usuarios.Queries
{
    public class ConsultarUsuarioPorIdQueryTests : BasePruebas
    {
        [Theory]
        [InlineData(1, "mgalician")]
        public async Task ConsultarUsuarioPorId_RespuestaCon_Valor(long id, string nombre)
        {
            var config = new MapperConfiguration(cfg => cfg.AddProfile(new UsuarioProfile()));
            var mapper = config.CreateMapper();

            var usuarioRepository = new UsuarioRepository(ConstruirContextoUsuarios());

            var query = new ConsultarUsuarioPorIdQuery() { Id = id };
            var handler = new ConsultarUsuarioPorIdHandler(usuarioRepository, mapper);
            var resultado = await handler.Handle(query, CancellationToken.None);

            Assert.NotNull(resultado);
            var usuario = (UsuarioDto) resultado.Datos;
            Assert.NotNull(usuario);
            Assert.True(usuario.Nombre == nombre);
        }
    }
}
