using Sitecore.ContentSearch;
using Sitecore.Data;
using Sitecore.Data.Items;
using System;

namespace BG.Feature.Inspiration.Models
{
    public interface IInspirationSearchResultItem
    {
        [IndexField(Constants.IndexFields.InspirationArticleId)]
        ID InspirationArticleId { get; set; }

        [IndexField(Constants.IndexFields.UpdatedDate)]
        DateTime UpdatedDate { get; set; }

        Item GetItem();
    }
}