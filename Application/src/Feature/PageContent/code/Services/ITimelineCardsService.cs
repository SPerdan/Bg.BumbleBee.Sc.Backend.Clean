using Sitecore.Data.Items;
using System.Collections.Generic;

namespace BG.Feature.PageContent.Services
{
    public interface ITimelineCardsService
    {
        IEnumerable<Item> PopulateTimelineCards();
    }
}