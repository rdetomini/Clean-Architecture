using CleanArchitecture.Domain.Interfaces;
using Mapster;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanArchitecture.Application.UseCases.Configuracao.GetAll
{
    public class GetAllConfiguracaoHandler(IConfiguracaoRepository configuracaoRepository)
    {
        protected readonly IConfiguracaoRepository _configuracaoRepository = configuracaoRepository;

        public async Task<List<GetAllConfiguracaoResponse>> Handle(GetAllConfiguracaoRequest command, CancellationToken cancellation)
        {
            var configuracoes = _configuracaoRepository.GetAll(cancellation);
            return configuracoes.Adapt<List<GetAllConfiguracaoResponse>>();
        }
    }
}
