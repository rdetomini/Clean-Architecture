using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanArchitecture.Domain.Entities
{
    public sealed class Usuario : BaseEntity
    {
        public string Nome { get; set; }
        public string Email { get; set; }
        public List<Jogada> Jogadas { get; set; }
    }
}
