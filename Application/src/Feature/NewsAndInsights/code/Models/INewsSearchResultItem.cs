using Sitecore.ContentSearch;
using Sitecore.Data;
using Sitecore.Data.Items;
using System;

namespace BG.Feature.NewsAndInsights.Models
{
    public interface INewsSearchResultItem
    {
        [IndexField(Constants.IndexFields.NewsId)]
        ID NewsId { get; set; }

        [IndexField(Constants.IndexFields.UpdatedDate)]
        DateTime UpdatedDate { get; set; }

        [IndexField(Constants.IndexFields.ContentTypeId)]
        ID ContentTypeId { get; set; }

        Item GetItem();
    }
}