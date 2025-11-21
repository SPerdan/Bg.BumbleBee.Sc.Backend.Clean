using BG.Foundation.ContentImport.Enums;
using BG.Foundation.ContentImport.Mappers;
using BG.Foundation.ContentImport.Models;
using BG.Foundation.ContentImport.Validators;
using Sitecore.Configuration;
using Sitecore.Data;
using Sitecore.Diagnostics;
using System;
using System.Collections.Generic;

namespace BG.Foundation.ContentImport.Services
{
    public class PropertyImportService : IPropertyImportService
    {
        private readonly PropertyMapper _propertyMapper;
        private readonly PropertyDataService _propertyDataService;

        public PropertyImportService()
        {
            Sitecore.Context.Database = Factory.GetDatabase(Constants.Settings.PropertyImportSettings.DefaultImportDatabase);
            _propertyMapper = new PropertyMapper();
            _propertyDataService = new PropertyDataService();
        }

        public PropertiesImportStatus ImportItems(IEnumerable<PropertyItem> propertyItems)
        {
            var propertiesImportStatus = new PropertiesImportStatus();

            foreach (var propertyItem in propertyItems)
            {
                try
                {
                    _propertyMapper.MapPropertyFields(propertyItem);

                    if (propertyItem.IsValid(out var propertyImportStatus))
                    {
                        propertyImportStatus.DevelopmentArticleId = propertyItem.SourceFieldDevelopmentArticleId;
                        propertyImportStatus.DevelopmentName = propertyItem.DevelopmentName;
                        propertyImportStatus.PropertyName = propertyItem.ItemName;
                        propertyImportStatus.Status = ID.IsNullOrEmpty(propertyItem.Id) ? ImportStatus.Created : ImportStatus.Updated;
                        propertyImportStatus.Language = propertyItem.Language.CultureInfo.Name;
                        
                        ImportItem(propertyItem);
                    }

                    propertiesImportStatus.PropertyImportStatuses.Add(propertyImportStatus);
                }
                catch (Exception ex)
                {
                    var errorMessage = $"Unable to import Property {propertyItem?.ItemName} for development with Development Article Id : {propertyItem?.SourceFieldDevelopmentArticleId}";
                    var propertyImportStatus = new PropertyImportStatus()
                    {
                        DevelopmentArticleId = propertyItem?.SourceFieldDevelopmentArticleId,
                        PropertyName = propertyItem?.ItemName,
                        Status = ImportStatus.UnableToImport,
                    };

                    propertyImportStatus.ErrorMessages.Add(errorMessage);
                    propertiesImportStatus.PropertyImportStatuses.Add(propertyImportStatus);

                    Log.Error(errorMessage, ex, this);
                }
            }

            return propertiesImportStatus;
        }

        public void ImportItem(PropertyItem propertyItem)
        {
            _propertyDataService.CreateItem(propertyItem, propertyItem.Language);
        }
    }
}
