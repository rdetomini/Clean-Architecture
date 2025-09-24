using Mapster;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanArchitecture.Application.UseCases.Configuracao.GetAll
{
    public class GetAllConfiguracaoMapper : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<Domain.Entities.Configuracao, GetAllConfiguracaoResponse>();
        }
    }
}
