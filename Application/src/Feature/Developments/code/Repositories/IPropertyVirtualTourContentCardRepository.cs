using BG.Foundation.BumbleBeeScSettings.Repositories;
using Sitecore.Data.Items;
using System.Collections.Generic;

namespace BG.Feature.Developments.Repositories
{
    public interface IPropertyVirtualTourContentCardRepository
    {
        Item GetPropertyVirtualTourContentCards(Item propertyPage);
    }
}
