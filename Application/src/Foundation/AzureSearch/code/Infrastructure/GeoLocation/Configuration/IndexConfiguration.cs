using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.AzureSearch.Infrastructure.Geolocation.Configuration
{
    [ExcludeFromCodeCoverage]
    [Service(typeof(IIndexConfiguration))]
    public class IndexConfiguration : IIndexConfiguration
    {
        public string AzureSearchConnectionString => System.Configuration.ConfigurationManager.ConnectionStrings["cloud.search"].ConnectionString;

        public string IndexName => Constants.Geolocation.GeoLocationIndexName;
    }
}