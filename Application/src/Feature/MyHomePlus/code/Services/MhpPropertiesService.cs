using BG.Feature.MyHomePlus.Models.Properties;
using BG.Feature.MyHomePlus.Repositories;
using BG.Foundation.AzureSearch.Models.PropertiesSearch;
using BG.Foundation.AzureSearch.Services.Mhp;
using BG.Foundation.Dictionary.Helpers;
using BG.Foundation.ExternalWebAPI.Models;
using BG.Foundation.JsonResults.Models.TableConfigurations;
using Sitecore.Data;
using Sitecore.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BG.Feature.MyHomePlus.Services
{
    public class MhpPropertiesService : IMhpPropertiesService
    {
        private readonly IMhpRepository _mhpRepository;
        private readonly IDictionaryExtensions _dictionaryExtensions;
        private readonly IMhpPropertiesSearchService _propertiesSearchService;

        public MhpPropertiesService(IMhpRepository mhpRepository, IDictionaryExtensions dictionaryExtensions, IMhpPropertiesSearchService propertiesSearchService)
        {
            _mhpRepository = mhpRepository;
            _dictionaryExtensions = dictionaryExtensions;
            _propertiesSearchService = propertiesSearchService;
        }

        public ITableData<PropertyData> GetPropertiesTableData(ID developmentId, int noOfItemsPerPage, IPropertiesQuery query, IEnumerable<UserProperty> userProperties)
        {
            try
            {
                var headings = _mhpRepository.GetHeadings("/TableColumnsName/MhpProperties");

                var propsResults = _propertiesSearchService.SearchDevelopmentProperties(query);

                var userPropertiesList = userProperties.ToList();
                if(!propsResults.Any() || !userPropertiesList.Any())
                {
                    return null;
                }

                var properties = _mhpRepository.GetPropertiesData(developmentId, headings, userPropertiesList, propsResults).ToList();

                return new TableData<PropertyData>
                {
                    Headings = headings,
                    Items = properties,
                    Configuration = GetConfiguration(noOfItemsPerPage, properties.Any())
                };
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, ex, this);
            }

            return null;
        }

        private ITableConfig GetConfiguration(int noOfItemsPerPage, bool hasItems)
        {
            return new TableConfig
            {
                ItemsPerPage = noOfItemsPerPage,
                HeaderTemplateMessage = hasItems ?
                    _dictionaryExtensions.Dictionary("/PropertiesMessage",
                    "Showing {start} to {end} of {rows} properties") :
                    _dictionaryExtensions.Dictionary("/NoPropertiesMessage",
                        "No properties available")
            };
        }
    }
}