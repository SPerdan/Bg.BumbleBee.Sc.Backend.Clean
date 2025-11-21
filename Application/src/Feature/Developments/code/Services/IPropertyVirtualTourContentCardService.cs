using Sitecore.Data;
using Sitecore.Data.Items;

namespace BG.Feature.Developments.Services
{
    public interface IPropertyVirtualTourContentCardService
    {
        Item GetPropertyVirtualTourContentCards(ID propertyId);
    }
}