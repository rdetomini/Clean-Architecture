using CleanArchitecture.Domain.Interfaces;
using CleanArchitecture.Infrastructure.Contexts;
using CleanArchitecture.Infrastructure.Repositories;
using Mapster;
using MapsterMapper;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanArchitecture.Application.Services
{
    public static class ServiceExtensions
    {
        public static void ConfigureApplicationApp(this IServiceCollection services)
        {
            var config = TypeAdapterConfig.GlobalSettings; 
            services.AddSingleton(config);       // registra a configuração no container
            services.AddDbContext<AppDbContext>();
            services.AddScoped<IMapper, ServiceMapper>(); // registra o mapper

        }
    }
}
