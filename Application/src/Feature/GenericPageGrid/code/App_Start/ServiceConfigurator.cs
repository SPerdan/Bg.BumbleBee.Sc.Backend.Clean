using BG.Feature.GenericPageGrid.Controllers;
using BG.Feature.GenericPageGrid.Repositories;
using BG.Feature.GenericPageGrid.Services;
using Microsoft.Extensions.DependencyInjection;
using Sitecore.DependencyInjection;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace BG.Feature.GenericPageGrid
{
    [ExcludeFromCodeCoverage]
    public class ServiceConfigurator : IServicesConfigurator
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Configure(IServiceCollection serviceCollection)
        {
            serviceCollection.AddScoped<IGenericPageGridRepository, GenericPageGridRepository>();
            serviceCollection.AddScoped<IGenericPageGridService, GenericPageGridService>();
            serviceCollection.AddTransient<GenericPageGridController>();
        }
    }
}