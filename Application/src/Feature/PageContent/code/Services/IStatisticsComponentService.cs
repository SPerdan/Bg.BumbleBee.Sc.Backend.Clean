using BG.Feature.PageContent.Models;
using Sitecore.Data.Items;
using System.Collections.Generic;
namespace BG.Feature.PageContent.Services
{
    public interface IStatisticsComponentService
    {
        IEnumerable<Item> GetStatisticsItems();
        Item GetBackgroundImage();
        StatisticsComponentModel MapSitecoreItems();
    }
}