namespace BG.Foundation.AzureSearch.Infrastructure.Geolocation.Configuration
{
    public interface IIndexConfiguration
    {
        string AzureSearchConnectionString { get; }

        string IndexName { get; }
    }
}
