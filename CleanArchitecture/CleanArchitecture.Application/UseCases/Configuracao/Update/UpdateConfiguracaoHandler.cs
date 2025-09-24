using CleanArchitecture.Domain.Interfaces;
using Mapster;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanArchitecture.Application.UseCases.Configuracao.Update
{
    public class UpdateConfiguracaoHandler(IConfiguracaoRepository configuracaoRepository, IUnitOfWork unitOfWork)
    {
        protected readonly IConfiguracaoRepository _configuracaoRepository = configuracaoRepository;
        protected readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<UpdateConfiguracaoResponse> Handle(UpdateConfiguracaoRequest updateConfiguracaoRequest, CancellationToken cancellation)
        {
            var configuracaoMap = updateConfiguracaoRequest.Adapt<Domain.Entities.Configuracao>();

            _configuracaoRepository.Update(configuracaoMap);
            await _unitOfWork.Commit(cancellation);

            return configuracaoMap.Adapt<UpdateConfiguracaoResponse>();
        }
    }
}
