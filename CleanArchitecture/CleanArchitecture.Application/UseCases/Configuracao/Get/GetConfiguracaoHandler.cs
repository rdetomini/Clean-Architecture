using CleanArchitecture.Domain.Interfaces;
using Mapster;
using MapsterMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanArchitecture.Application.UseCases.Configuracao.Get
{
    public class GetConfiguracaoHandler(IConfiguracaoRepository configuracaoRepository)
    {
        protected readonly IConfiguracaoRepository _configuracaoRepository = configuracaoRepository;
        public async Task<GetConfiguracaoResponse> Handle(GetConfiguracaoRequest configuracaoRequest, CancellationToken cancellation)
        {
            var configuracao = await _configuracaoRepository.GetById(configuracaoRequest.Id, cancellation);

            return configuracao.Adapt<GetConfiguracaoResponse>();
        }
    }
}
