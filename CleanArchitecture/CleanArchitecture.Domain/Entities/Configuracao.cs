using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanArchitecture.Domain.Entities
{
    public sealed class Configuracao : BaseEntity
    {
        public string Palavra { get; set; }
        public List<Jogada> Jogadas { get; set; }
    }
}
