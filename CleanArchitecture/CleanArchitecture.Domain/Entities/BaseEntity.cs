using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanArchitecture.Domain.Entities
{
    public class BaseEntity
    {
        public long Id { get; set; }
        public DateTimeOffset DataCadastro { get; set; } = DateTimeOffset.Now;
    }
}
