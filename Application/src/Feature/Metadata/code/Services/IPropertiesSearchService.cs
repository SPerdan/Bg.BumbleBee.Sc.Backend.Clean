using BG.Feature.Developments.Metadata.PropertiesSearch;
using BG.Feature.Metadata.Models.PropertiesSearch;

namespace BG.Feature.Metadata.Services
{
    public interface IPropertiesSearchService
    {
        PropertyItem GetPropertyById(IPropertiesQuery query);
    }
}