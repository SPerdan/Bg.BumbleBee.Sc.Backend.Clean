using BG.Foundation.AzureSearch.Models.PropertiesSearch;
using BG.Foundation.AzureSearch.Services.Mhp;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using Sitecore.Data.Items;
using Sitecore.Diagnostics;
using System;

namespace BG.Foundation.Common.Services
{
    public class MhpDevelopmentService : IMhpDevelopmentService
    {
        private readonly IMhpPropertiesSearchService _mhpSearchService;

        public MhpDevelopmentService(IMhpPropertiesSearchService mhpSearchService)
        {
            _mhpSearchService = mhpSearchService;
        }

        public Item GetDevelopment(Item propertyItem)
        {
            var development = propertyItem != null
                ? ItemExtensions.GetAncestorItem(propertyItem, BaseTemplates.Templates.MyHomePlusPages.MyHomePlusDevelopmentPage) : null;

            return development;
        }

        public Item GetProperty(string siteCode, string plotCode = "")
        {
            try
            {
                var query = new PropertiesQuery
                {
                    SiteCode = siteCode,
                    PlotCode = plotCode,
                    UseFallBackItem = true
                };

                return _mhpSearchService.GetPropertyItem(query);
            }
            catch (Exception ex)
            {
                Log.Error($"Error on mhp Get property: Message: {ex.Message} StackTrace: {ex.StackTrace}", ex, this);
            }

            return null;
        }
    }
}