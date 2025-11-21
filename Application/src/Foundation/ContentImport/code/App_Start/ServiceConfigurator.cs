using BG.Foundation.ContentImport.Controllers;
using BG.Foundation.ContentImport.Services;
using Microsoft.Extensions.DependencyInjection;
using Sitecore.DependencyInjection;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace BG.Foundation.ContentImport
{
    [ExcludeFromCodeCoverage]
    public class ServiceConfigurator : IServicesConfigurator
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Configure(IServiceCollection serviceCollection)
        {
            serviceCollection.AddTransient<PropertyImportController>();
            serviceCollection.AddScoped<IPropertyImportService, PropertyImportService>();
            serviceCollection.AddScoped<IPropertyFileReaderService, PropertyFileReaderService>();
        }
    }
}