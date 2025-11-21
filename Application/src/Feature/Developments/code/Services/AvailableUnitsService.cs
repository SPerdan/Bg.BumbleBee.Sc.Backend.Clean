using BG.Feature.Developments.Models;
using BG.Feature.Developments.Models.AvailableUnits;
using BG.Feature.Developments.Repositories;
using BG.Foundation.BumbleBeeScSettings.Models;
using BG.Foundation.Dictionary.Helpers;
using BG.Foundation.JsonResults.Models.TableConfigurations;
using BG.Foundation.Utilities.Extensions;
using Sitecore.Data.Items;
using Sitecore.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BG.Feature.Developments.Services
{
    public class AvailableUnitsService : IAvailableUnitsService
    {
        private readonly IDevelopmentsRepository _developmentsRepository;

        private readonly IDictionaryExtensions _dictionaryExtensions;

        public AvailableUnitsService(IDevelopmentsRepository developmentsRepository, IDictionaryExtensions dictionaryExtensions)
        {
            _developmentsRepository = developmentsRepository;
            _dictionaryExtensions = dictionaryExtensions;
        }

        public AvailableUnitsTableData AvailableUnitsTableData(int noOfItemsPerPage, string componentDataSourceId)
        {
            try
            {
                var componentDataSource = _developmentsRepository.GetSource(componentDataSourceId);

                var availableUnitsTableData = GetAvailableUnitsItems(componentDataSource).ToList();

                return new AvailableUnitsTableData()
                {
                    Legend = GetAvailableUnitsKey(),
                    Headings = _developmentsRepository.GetHeadings("/TableColumnsName/AvailableUnits"),
                    Items = availableUnitsTableData,
                    Configuration = GetConfiguration(noOfItemsPerPage, availableUnitsTableData.Any())
                };
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, ex, this);
            }

            return null;
        }

        private IEnumerable<PropertyData> GetAvailableUnitsItems(Item componentDataSource)
        {
            var availableUnitsItems = GetAvailableUnitsItem(componentDataSource);

            var availableUnitsKeys = availableUnitsItems.ToList();

            if (!availableUnitsKeys.Any())
            {
                return new List<PropertyData>();
            }

            var headings = _developmentsRepository.GetHeadings("/TableColumnsName/AvailableUnits");

            var properties = new List<PropertyData>();

            foreach (var availableUnitsKey in availableUnitsKeys)
            {
                var property = new PropertyData();

                foreach (var key in headings.Keys)
                {
                    var propertyField = availableUnitsKey.GetPropertyByName(key).Name;

                    if (string.Equals(propertyField, Constants.AvailableUnits.PropertyName.UnitTypes, StringComparison.CurrentCultureIgnoreCase))
                    {
                        var availableUnitsTypes = availableUnitsKey.UnitTypes.Select(GetAvailableUnitsType).ToList();

                        property.Fields.Add(key, availableUnitsTypes);
                    }
                    else if (string.Equals(propertyField, Constants.AvailableUnits.PropertyName.UnitOccupiersButton, StringComparison.CurrentCultureIgnoreCase))
                    {
                        var unitOccupiersButton = GetButton(availableUnitsKey);

                        property.Fields.Add(key, unitOccupiersButton);
                    }
                    else
                    {
                        var propertyFieldValue = PropertyFieldValue(availableUnitsKey, key);

                        property.Fields.Add(key, propertyFieldValue);
                    }
                }

                if (property.Fields.All(pair => pair.Value == null))
                {
                    continue;
                }

                properties.Add(property);
            }

            return properties;
        }

        private static string PropertyFieldValue(AvailableUnitsItem availableUnitsItem, string key)
        {
            return availableUnitsItem.GetPropertyByName(key).GetValue(availableUnitsItem, null) == null ? string.Empty
                : availableUnitsItem.GetPropertyByName(key).GetValue(availableUnitsItem, null).ToString();
        }

        private static Button GetButton(AvailableUnitsItem availableUnitsKey)
        {
            return new Button()
            {
                Name = availableUnitsKey.UnitOccupiersButton.Name,
                Url = availableUnitsKey.UnitOccupiersButton.Url,
            };
        }

        private static AvailableUnitsType GetAvailableUnitsType(AvailableUnitsType availableUnitsType)
        {
            return new AvailableUnitsType()
            {
                Name = availableUnitsType.Name,
                Type = availableUnitsType.Type
            };
        }

        private IEnumerable<AvailableUnitsKey> GetAvailableUnitsKey()
        {
            var keysItems = _developmentsRepository.GetItem(SitecoreItems.AvailableUnitsSettings.Key)?.Children.ToList();

            return keysItems?.Select(key => _developmentsRepository.GetKeyItem(key)).ToList();
        }

        private IEnumerable<AvailableUnitsItem> GetAvailableUnitsItem(Item componentDataSource)
        {
            var unitsItems = componentDataSource?.Children.ToList();

            return unitsItems?.Select(unit => _developmentsRepository.GetUnitItem(unit)).ToList();
        }

        private ITableConfig GetConfiguration(int noOfItemsPerPage, bool hasItems)
        {
            return new TableConfig()
            {
                ItemsPerPage = noOfItemsPerPage,
                HeaderTemplateMessage = hasItems ?
                    _dictionaryExtensions.Dictionary("/AvailableUnitsMessage",
                        "Showing {0} to {1} of {2} available units") :
                    _dictionaryExtensions.Dictionary("/NoAvailableUnitsMessage",
                        "No units available")
            };
        }
    }
}