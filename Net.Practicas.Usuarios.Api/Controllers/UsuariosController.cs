using MediatR;
using Microsoft.AspNetCore.Mvc;
using Net.Practicas.Usuarios.Application.Dtos.Usuario;
using Net.Practicas.Usuarios.Application.Features.Usuario.Commands;
using Net.Practicas.Usuarios.Application.Features.Usuario.Queries;

namespace Net.Practicas.Usuarios.Api.Controllers
{
    [ApiController]
    [Route("v1/practicas/[controller]")]
    public class UsuariosController : ControllerBase
    {
        private readonly IMediator _mediator;
        public UsuariosController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost(Name = "Registrar")]
        public async Task<IActionResult> Registrar(RegistrarUsuarioDto registrarUsuarioDto)
        {
            var command = new RegistrarUsuarioCommand() { RegistrarUsuarioDto = registrarUsuarioDto };
            var resut = await _mediator.Send(command);
            return Ok(resut);
        }

        [HttpPost("activar", Name = "Activar")]
        public async Task<IActionResult> Activar(UsuarioIdDto usuarioIdDto)
        {
            var command = new ActivarUsuarioPorIdCommand() { UsuarioIdDto = usuarioIdDto };
            var result = await _mediator.Send(command); 
            return Ok(result);
        }

        [HttpGet(Name = "Consultar")]
        public async Task<IActionResult> Consultar()
        {
            var query = new ConsultarUsuariosQuery();
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpGet("{id}", Name = "ConsultarPorId")]
        public async Task<IActionResult> ConsultarPorId(long id)
        {
            var query = new ConsultarUsuarioPorIdQuery() { Id = id };
            var result = await _mediator.Send(query);
            return Ok(result);
        }
    }
}
