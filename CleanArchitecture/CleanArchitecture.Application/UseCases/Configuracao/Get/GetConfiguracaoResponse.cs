using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanArchitecture.Application.UseCases.Configuracao.Get
{
    public class GetConfiguracaoResponse
    {
        public long Id { get; set; }
        public string Palavra { get; set; }
        public DateTimeOffset DataCadastro { get; set; }
    }
}
