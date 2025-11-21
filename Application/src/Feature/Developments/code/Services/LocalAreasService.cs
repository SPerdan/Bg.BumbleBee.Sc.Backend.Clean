using BG.Feature.Developments.Models.LocalArea;
using BG.Feature.Developments.Repositories;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using BG.Foundation.QueryStringsManager.Utils;
using Sitecore.Data;
using Sitecore.Diagnostics;
using System;
using Sitecore.Data.Items;
using System.Linq;
using Sitecore;

namespace BG.Feature.Developments.Services
{
    public class LocalAreasService : ILocalAreasService
    {
        private readonly IDevelopmentsRepository _developmentsRepository;

        public LocalAreasService(IDevelopmentsRepository developmentsRepository)
        {
            _developmentsRepository = developmentsRepository;
        }

        public LocalAreaItem PopulateLocalAreasResults(string componentDataSourceId, string developmentId, string propertyId = null)
        {
            try
            {
                PropertyCoordinates propertyCoordinates = null;

                if (string.IsNullOrWhiteSpace(developmentId))
                {
                    return null;
                }

                if (ShortID.TryParse(developmentId, out var developmentPageId))
                {
                    var developmentPageItem = Context.Database.GetItem(developmentPageId.ToID());
                    if (!string.IsNullOrWhiteSpace(propertyId) && ShortID.TryParse(propertyId, out var propertyPageId))
                    {                        
                        var propertyPageItem = Context.Database.GetItem(propertyPageId.ToID());
                        propertyCoordinates = GetPropertyCoordinates(developmentPageItem, propertyPageItem);
                        return _developmentsRepository.GetLocalAreaItems(componentDataSourceId, developmentPageItem, propertyCoordinates.Latitude, propertyCoordinates.Longitude);
                    }
                    else
                    {
                        return _developmentsRepository.GetLocalAreaItems(componentDataSourceId, developmentPageItem);
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, ex, this);
            }

            return null;
        }

        public Item GetPropertyLocalArea()
        {
            Item propertyLocalAreaItem = null;
            var developmentId = QueryStringsHelper.RequestQueryString(Foundation.BumbleBeeScSettings.Constants.QueryStrings.DevelopmentId);
            if (ShortID.TryParse(developmentId, out var developmentPageId))
            {
                var developmentPage = _developmentsRepository.GetItem(developmentPageId.ToID());
                if (developmentPage != null && ShowPropertyLocalArea(developmentPage))
                {
                    Item developmentLocalAreaItem = GetDevelopmentLocalAreaItem(developmentPage);
                    if (developmentLocalAreaItem != null)
                    {
                        propertyLocalAreaItem = developmentLocalAreaItem;
                    }
                }
            }
            return propertyLocalAreaItem;
        }

        private Item GetDevelopmentLocalAreaItem(Item developmentPage)
        {
            var localAreaRendering = _developmentsRepository.GetItemRendering(developmentPage, SitecoreItems.Renderings.DevelopmentLocalAreaId);
            if (localAreaRendering != null && localAreaRendering.Settings.DataSource != null)
            {
                var dataSource = ItemExtensions.GetItemById(new ID(localAreaRendering.Settings.DataSource));
                if (dataSource != null && dataSource.TemplateID == Templates.LocalAreas.ID)
                {
                    return dataSource;
                }
            }
            return null;
        }

        private bool ShowPropertyLocalArea(Item developmentPage)
        {
            var propertyId = QueryStringsHelper.RequestQueryString(Foundation.BumbleBeeScSettings.Constants.QueryStrings.PropertyId);
            if (!string.IsNullOrWhiteSpace(propertyId) && ShortID.TryParse(propertyId, out var propertyPageId))
            {
                var propertyPage = _developmentsRepository.GetItem(propertyPageId.ToID());
                if (propertyPage != null)
                {
                    var propertyCoordinates = GetPropertyCoordinates(developmentPage, propertyPage);
                    if (propertyCoordinates == null)
                    {
                        return false;
                    }
                    return !string.IsNullOrWhiteSpace(propertyCoordinates.Longitude) && !string.IsNullOrWhiteSpace(propertyCoordinates.Latitude);
                }
            }
            return false;
        }

        private PropertyCoordinates GetPropertyCoordinates(Item developmentPage, Item propertyPage)
        {
            var siteCode = propertyPage[Templates.Pages.PropertyPage.Fields.SiteCode] ?? string.Empty;
            var plotCode = propertyPage[Templates.Pages.PropertyPage.Fields.PlotCode] ?? string.Empty;

            var rootPath = Sitecore.Configuration.Settings.GetSetting(Constants.SettingsItems.PropertyCoordinatesFolder);

            Item localAreaItem = null;
            var longitude = string.Empty;
            var latitude = string.Empty;

            if (!string.IsNullOrWhiteSpace(rootPath))
            {
                if (!string.IsNullOrWhiteSpace(siteCode) && !string.IsNullOrWhiteSpace(plotCode))
                {
                    localAreaItem = GetPropertyCoordinatesItem($"{rootPath}/{siteCode}/{plotCode}");
                    if (localAreaItem != null)
                    {
                        longitude = localAreaItem[Templates.PropertyCoordinates.Fields.Longitude];
                        latitude = localAreaItem[Templates.PropertyCoordinates.Fields.Latitude];
                    }
                }
            }

            if (localAreaItem == null)
            {
                return null;
            }

            if (!ValidatePropertyCoordinates(longitude, latitude))
            { 
                return null;
            }

            if (string.IsNullOrWhiteSpace(longitude) && string.IsNullOrWhiteSpace(latitude))
            {
                longitude = developmentPage[Templates.Pages.DevelopmentPage.Fields.Longitude];
                latitude = developmentPage[Templates.Pages.DevelopmentPage.Fields.Latitude];
            }

            if (!ValidatePropertyCoordinates(longitude, latitude))
            {
                return null;
            }

            return new PropertyCoordinates() { Longitude = longitude, Latitude = latitude };
        }

        private bool ValidatePropertyCoordinates(string longitude, string latitude)
        {
            if (string.IsNullOrWhiteSpace(longitude) ^ string.IsNullOrWhiteSpace(latitude))
            {
                return false;
            }
            return true;
        }

        private Item GetPropertyCoordinatesItem(string path)
        {
            Item value = null;
            var folderItem = ItemExtensions.GetItemByPath(path, true);
            if (folderItem != null)
            {
                if (folderItem.HasChildren && folderItem.Children.Any(a => a.TemplateID == Templates.PropertyCoordinates.ID))
                {
                    value = folderItem.Children.First(f => f.TemplateID == Templates.PropertyCoordinates.ID);
                }
            }
            return value;
        }
    }
}