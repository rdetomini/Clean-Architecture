using CleanArchitecture.Application.UseCases.Usuario.Create;
using CleanArchitecture.Application.UseCases.Usuario.Get;
using CleanArchitecture.Application.UseCases.Usuario.GetAll;
using CleanArchitecture.Application.UseCases.Usuario.Update;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Wolverine;
namespace CleanArchitecture.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuariosController : ControllerBase
    {
        private readonly IMessageBus _mediator;

        public UsuariosController(IMessageBus mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateUsuarioRequest usuarioRequest)
        {
            var usuario = await _mediator.InvokeAsync<CreateUsuarioResponse>(usuarioRequest);
            return Ok(usuario);
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] UpdateUsuarioRequest usuarioRequest)
        {
            var usuario = await _mediator.InvokeAsync<UpdateUsuarioResponse>(usuarioRequest);
            return Ok(usuario);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById([FromBody] GetUsuarioRequest usuarioRequest)
        {
            var usuario = await _mediator.InvokeAsync<GetUsuarioResponse>(usuarioRequest);
            return Ok(usuario);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            await _mediator.InvokeAsync<GetAllUsuarioResponse>(new GetAllUsuarioRequest());
            return Ok();
        }
    }
}
