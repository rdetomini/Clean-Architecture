using Mapster;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanArchitecture.Application.UseCases.Configuracao.Create
{
    public class CreateConfiguracaoMapper : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<Domain.Entities.Configuracao, CreateConfiguracaoResponse>();
            config.NewConfig<CreateConfiguracaoRequest, Domain.Entities.Configuracao>();
        }
    }
}
