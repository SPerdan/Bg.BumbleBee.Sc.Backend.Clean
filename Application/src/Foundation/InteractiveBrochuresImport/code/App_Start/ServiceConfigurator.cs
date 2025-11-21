using BG.Foundation.InteractiveBrochuresImport.Controllers;
using Microsoft.Extensions.DependencyInjection;
using Sitecore.DependencyInjection;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using BG.Foundation.InteractiveBrochuresImport.Services;

namespace BG.Foundation.InteractiveBrochuresImport
{
    [ExcludeFromCodeCoverage]
    public class ServiceConfigurator : IServicesConfigurator
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Configure(IServiceCollection serviceCollection)
        {
            serviceCollection.AddTransient<InteractiveBrochuresImportController>();
            serviceCollection.AddScoped<IInteractiveBrochuresImportService, InteractiveBrochuresImportService>();
            serviceCollection.AddScoped<IInteractiveBrochuresDataService, InteractiveBrochuresDataService>();
        }
    }
}