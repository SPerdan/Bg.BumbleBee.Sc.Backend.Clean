using BG.Feature.PageContent.Models;
using BG.Feature.PageContent.Repositories;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using Sitecore.Data.Items;
using Sitecore.Diagnostics;
using Sitecore.Mvc.Presentation;
using System;
using System.Collections.Generic;

namespace BG.Feature.PageContent.Services
{
    public class StatisticsComponentService : IStatisticsComponentService
    {
        private readonly IPageContentRepository _pageContentRepository;

        public StatisticsComponentService(IPageContentRepository pageContentRepository)
        {
            _pageContentRepository = pageContentRepository;
        }

        public IEnumerable<Item> GetStatisticsItems()
        {
            try
            {
                return ItemExtensions.GetMultilistItems(RenderingContext.CurrentOrNull.Rendering.Item, Templates.Statistics.Fields.StatisticsTileSource);
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, ex, this);
            }
            return new List<Item>();
        }

        public Item GetBackgroundImage()
        {
            try
            {
                return _pageContentRepository.GetImageField(Templates.Statistics.Fields.Image)?.MediaItem;
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, ex, this);
            }
            return null;
        }

        public StatisticsComponentModel MapSitecoreItems()
        {
            var model = new StatisticsComponentModel();
            var multiListItems = GetStatisticsItems();
            if (multiListItems != null)
            {
                model.StatisticsComponentTiles = multiListItems;
            }

            var imageItem = GetBackgroundImage();
            if (imageItem != null)
            {
                model.BackgroundImageItem = imageItem;
            }

            return model;
        }


    }
}