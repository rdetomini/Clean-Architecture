using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanArchitecture.Domain.Entities
{
    public sealed class Jogada : BaseEntity
    {
        public long UsuarioId { get; set; }
        public long ConfiguracaoId { get; set; }
        public string Palavra { get; set; }
        public Usuario Usuario { get; set; }
        public Configuracao Configuracao { get; set; }
    }
}
