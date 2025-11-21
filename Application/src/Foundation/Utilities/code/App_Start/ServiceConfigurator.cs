using BG.Foundation.Utilities.Utils;
using BG.Foundation.Utilities.Validators;
using Microsoft.Extensions.DependencyInjection;
using Sitecore.DependencyInjection;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace BG.Foundation.Utilities
{
    [ExcludeFromCodeCoverage]
    public class ServiceConfigurator : IServicesConfigurator
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Configure(IServiceCollection serviceCollection)
        {
            serviceCollection.AddTransient<IAntiForgeryTokenValidator, AntiForgeryTokenValidator>();
            serviceCollection.AddSingleton<IDateTimeWrapper, DateTimeWrapper>();
            serviceCollection.AddSingleton<IDataTableToHTML, DataTableToHTML>();
        }
    }
}