using CleanArchitecture.Domain.Entities;
using CleanArchitecture.Domain.Interfaces;
using CleanArchitecture.Infrastructure.Contexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanArchitecture.Infrastructure.Repositories
{
    public class ConfiguracaoRepository : BaseRepository<Configuracao>, IConfiguracaoRepository
    {
        public ConfiguracaoRepository(AppDbContext context) : base(context)
        {
        }
    }
}
