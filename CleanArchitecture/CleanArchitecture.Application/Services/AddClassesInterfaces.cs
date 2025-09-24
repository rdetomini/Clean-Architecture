using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyModel;
using Scrutor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace CleanArchitecture.Application.Services
{
    public static class AddClassesInterfaces
    {
        // Faz o registro das injeções de dependencias
        public static IServiceCollection AddAllServices(this IServiceCollection services, string assemblyPrefix)
        {
            var assemblies = AppDomain.CurrentDomain.GetAssemblies()
                .Where(a => !a.IsDynamic && a.FullName.StartsWith(assemblyPrefix));

            services.Scan(scan => scan
                .FromAssemblies(assemblies)
                .AddClasses(classes => classes.Where(c => c.IsClass && !c.IsAbstract))
                .AsMatchingInterface()
                .WithScopedLifetime()
            );

            return services;
        }

    }
}
