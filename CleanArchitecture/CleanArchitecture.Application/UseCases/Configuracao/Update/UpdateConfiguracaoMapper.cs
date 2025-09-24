using Mapster;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanArchitecture.Application.UseCases.Configuracao.Update
{
    public class UpdateConfiguracaoMapper : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<Domain.Entities.Configuracao, UpdateConfiguracaoResponse>();
            config.NewConfig<UpdateConfiguracaoRequest, Domain.Entities.Configuracao>();
        }
    }
}
