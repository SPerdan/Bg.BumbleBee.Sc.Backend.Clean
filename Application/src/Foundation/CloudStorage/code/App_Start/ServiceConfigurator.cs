using BG.Foundation.CloudStorage.Repositories;
using BG.Foundation.CloudStorage.Services;
using Microsoft.Extensions.DependencyInjection;
using Sitecore.DependencyInjection;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace BG.Foundation.CloudStorage
{
    [ExcludeFromCodeCoverage]
    public class ServiceConfigurator : IServicesConfigurator
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Configure(IServiceCollection serviceCollection)
        {
            serviceCollection.AddScoped<ICloudStorageRepository, CloudStorageRepository>();
            serviceCollection.AddScoped<ICloudStorageRepositoryService, CloudStorageRepositoryService>();
        }
    }
}