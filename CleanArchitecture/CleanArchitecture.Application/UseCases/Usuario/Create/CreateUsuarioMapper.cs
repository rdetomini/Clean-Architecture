using Mapster;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanArchitecture.Application.UseCases.Usuario.Create
{
    public class CreateUsuarioMapper : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<CreateUsuarioRequest, Domain.Entities.Usuario>();
            config.NewConfig<Domain.Entities.Usuario, CreateUsuarioResponse>();
        }
    }
}
