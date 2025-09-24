using CleanArchitecture.Domain.Interfaces;
using Mapster;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanArchitecture.Application.UseCases.Configuracao.Create
{
    public class CreateConfiguracaoHandler(IConfiguracaoRepository configuracaoRepository, IUnitOfWork unitOfWork)
    {
        protected readonly IConfiguracaoRepository _configuracaoRepository = configuracaoRepository;
        protected readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<CreateConfiguracaoResponse> Handle(CreateConfiguracaoRequest configuracaoRequest, CancellationToken cancellation)
        {
            var configuracaoMap = configuracaoRequest.Adapt<Domain.Entities.Configuracao>();
            _configuracaoRepository.Create(configuracaoMap);
            await _unitOfWork.Commit(cancellation);

            return configuracaoMap.Adapt<CreateConfiguracaoResponse>();
        }
    }
}
