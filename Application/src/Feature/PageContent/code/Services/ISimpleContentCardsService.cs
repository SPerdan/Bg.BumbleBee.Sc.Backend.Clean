using BG.Feature.PageContent.Models;
using Sitecore.Data.Items;
using System.Collections.Generic;

namespace BG.Feature.PageContent.Services
{
    public interface ISimpleContentCardsService
    {
        IEnumerable<SimpleContentCardModel> GetSimpleContentCards();
        SimpleContentCardModel GetSimpleContentCard();
    }
}
