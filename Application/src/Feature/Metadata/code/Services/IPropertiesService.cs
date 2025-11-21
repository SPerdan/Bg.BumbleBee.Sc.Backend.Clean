using Sitecore.Data;

namespace BG.Feature.Metadata.Services
{
    public interface IPropertiesService
    {
        string GetPropertyDescription(ID propertyId, ID developmentPageId);
    }
}
