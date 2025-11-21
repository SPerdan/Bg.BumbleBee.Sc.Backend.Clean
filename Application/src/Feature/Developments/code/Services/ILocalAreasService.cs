using BG.Feature.Developments.Models.LocalArea;
using Sitecore.Data.Items;

namespace BG.Feature.Developments.Services
{
    public interface ILocalAreasService
    {
        LocalAreaItem PopulateLocalAreasResults(string componentDataSourceId, string developmentId, string propertyId = null);
        Item GetPropertyLocalArea();
    }
}