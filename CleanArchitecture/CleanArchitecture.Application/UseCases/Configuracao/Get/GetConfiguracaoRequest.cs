using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanArchitecture.Application.UseCases.Configuracao.Get
{
    public sealed record GetConfiguracaoRequest
    {
        public GetConfiguracaoRequest(long id)
        {
            this.Id = id;
        }
        public long Id { get; set; }
    }
}
