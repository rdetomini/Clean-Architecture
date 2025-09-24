using Mapster;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanArchitecture.Application.UseCases.Usuario.Update
{
    public class UpdateUsuarioMapper : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<Domain.Entities.Usuario, UpdateUsuarioResponse>();
            config.NewConfig<UpdateUsuarioRequest, Domain.Entities.Usuario>();
        }
    }
}
