using Sitecore.ContentSearch;
using Sitecore.ContentSearch.Azure;
using Sitecore.ContentSearch.Azure.Http;
using Sitecore.ContentSearch.Azure.Schema;
using Sitecore.ContentSearch.Maintenance;
using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.AzureSearch.Infrastructure.Geolocation.Providers
{
    [ExcludeFromCodeCoverage]
    public class AzureSearchIndexWithGeoLocation : CloudSearchProviderIndex
    {
        public AzureSearchIndexWithGeoLocation(string name, string connectionStringName, string totalParallelServices, IIndexPropertyStore propertyStore)
            : base(name, connectionStringName, totalParallelServices, propertyStore, null, new ServiceCollectionClient(), new CloudSearchProviderIndexName(new FactoryWrapper()))
        {
        }

        public new ICloudSearchIndexSchemaBuilder SchemaBuilder
        {
            get;
            set;
        }

        public new ISearchService SearchService
        {
            get;
            set;
        }

        public new ICloudSearchIndexConfiguration CloudConfiguration
        {
            get;
            set;
        }

        internal string ConnectionStringName
        {
            get;
            set;
        }

        public override IProviderSearchContext CreateSearchContext(Sitecore.ContentSearch.Security.SearchSecurityOptions options = Sitecore.ContentSearch.Security.SearchSecurityOptions.EnableSecurityCheck)
        {
            return new AzureSearchWithGeoLocationContext(this, ServiceCollectionClient, options);
        }
    }
}