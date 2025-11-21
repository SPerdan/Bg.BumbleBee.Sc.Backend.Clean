using Sitecore.Data.Items;
using System.Collections.Generic;

namespace BG.Feature.Brand.Services
{
    public interface IBrandService
    {
        IEnumerable<Item> GetBrands();
    }
}