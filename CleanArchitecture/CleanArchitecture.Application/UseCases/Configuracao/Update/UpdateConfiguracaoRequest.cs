using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanArchitecture.Application.UseCases.Configuracao.Update
{
    public class UpdateConfiguracaoRequest
    {
        public long Id { get; set; }
        public string Palavra { get; set; }
    }
}
