using CleanArchitecture.Application.UseCases.Configuracao.Create;
using CleanArchitecture.Application.UseCases.Configuracao.Get;
using CleanArchitecture.Application.UseCases.Configuracao.GetAll;
using CleanArchitecture.Application.UseCases.Configuracao.Update;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Wolverine;

namespace CleanArchitecture.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ConfiguracoesController : ControllerBase
    {
        private readonly IMessageBus _mediator;

        public ConfiguracoesController(IMessageBus mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateConfiguracaoRequest configuracaoRequest)
        {
            var configuracao = await _mediator.InvokeAsync<CreateConfiguracaoResponse>(configuracaoRequest);
            return Ok(configuracao);
        }
        [HttpPut]
        public async Task<IActionResult> Update([FromBody] UpdateConfiguracaoRequest configuracaoRequest)
        {
            var configuracao = await _mediator.InvokeAsync<UpdateConfiguracaoResponse>(configuracaoRequest);
            return Ok(configuracao);
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var configuracoes = await _mediator.InvokeAsync<List<GetAllConfiguracaoResponse>>(new GetAllConfiguracaoRequest());
            return Ok(configuracoes);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById([FromQuery] long id)
        {
            var configuracao = await _mediator.InvokeAsync<GetConfiguracaoResponse>(new GetConfiguracaoRequest(id));
            return Ok(configuracao);
        }
    }
}
