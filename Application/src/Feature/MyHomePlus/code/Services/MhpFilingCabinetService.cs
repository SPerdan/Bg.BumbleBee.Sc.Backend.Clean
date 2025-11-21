using BG.Feature.MyHomePlus.Models.FilingCabinet;
using BG.Feature.MyHomePlus.Repositories;
using BG.Foundation.BumbleBeeScSettings.Models;
using BG.Foundation.Dictionary.Helpers;
using BG.Foundation.ExternalWebAPI.Models.AdminPlusModels;
using BG.Foundation.JsonResults.Models.TableConfigurations;
using BG.Foundation.Utilities.Extensions;
using Sitecore;
using Sitecore.Configuration;
using Sitecore.Data.Items;
using System.Collections.Generic;
using System.Linq;

namespace BG.Feature.MyHomePlus.Services
{
    public class MhpFilingCabinetService : IMhpFilingCabinetService
    {
        private readonly IMhpRepository _mhpRepository;
        private readonly IDictionaryExtensions _dictionaryExtensions;

        public MhpFilingCabinetService(IMhpRepository mhpRepository, IDictionaryExtensions dictionaryExtensions)
        {
            _mhpRepository = mhpRepository;
            _dictionaryExtensions = dictionaryExtensions;
        }

        public FilingCabinet GetTabInfo()
        {
            var tabItems = _mhpRepository.GetAllTabItems();
            var filingCabinetTabs = new List<TabItem>();

            var siteCode = Context.Item != null
                ? Context.Item[Foundation.BaseTemplates.Templates.MyHomePlusProperty.Fields.SiteCode]
                : string.Empty;
            var plotCode = Context.Item != null
                ? Context.Item[Foundation.BaseTemplates.Templates.MyHomePlusProperty.Fields.PlotCode]
                : string.Empty;

            var filingCabinet = new FilingCabinet
            {
                Title = _mhpRepository.GetComponentTitle(),
                SiteCode = siteCode,
                PlotCode = plotCode
            };

            if (Context.PageMode.IsNormal)
            {
                var propertyDocuments = _mhpRepository.GetFilingCabinetItems(siteCode, plotCode);
                GetDocumentCount(tabItems, propertyDocuments, filingCabinetTabs);

                if (propertyDocuments == null || propertyDocuments.Success.Equals(false))
                {
                    filingCabinet.Success = false;
                    filingCabinet.Message = _dictionaryExtensions.Dictionary("/ErrorReceivingJson",
                        "Data could not be loaded. Please refresh your page or try again later.");

                    return filingCabinet;
                }
            }
            else
            {
                filingCabinetTabs.AddRange(tabItems.Select(item => new TabItem() { Item = item }));
            }

            filingCabinet.TabItems = filingCabinetTabs;

            return filingCabinet;
        }

        public FilingCabinetTableData GetFilingCabinetData(string categoryType, int noOfItemsPerPage, string siteCode, string plotCode)
        {
            var viewText = _dictionaryExtensions.Dictionary("/View", "View");

            var filingDataModel = new FilingCabinetTableData();

            var adminPlusData = _mhpRepository.GetFilingCabinetItems(siteCode, plotCode, categoryType);

            if (adminPlusData == null || adminPlusData.Success.Equals(false))
            {
                filingDataModel.Success = false;
                filingDataModel.Message = _dictionaryExtensions.Dictionary("/ErrorReceivingJson",
                    "Data could not be loaded. Please refresh your page or try again later.");

                return filingDataModel;
            }

            var sitecoreDictionaryItems = _dictionaryExtensions.DictionaryItems(
                Settings.GetSetting(Constants.FilingCabinet.FilingCabinetDictionaryPath));

            var filingCabinetItems = new List<FilingCabinetData>();

            if (adminPlusData?.FillingCabinet != null && adminPlusData.FillingCabinet.Any())
            {
                foreach (var item in adminPlusData.FillingCabinet)
                {
                    foreach (var document in item.Documents)
                    {
                        var filingCabinetItem = new FilingCabinetData()
                        {
                            Button = new ViewButton()
                            {
                                Name = viewText,
                                Url = document.DownloadUrl,
                                Tooltip = _dictionaryExtensions.Dictionary("/ViewButtonTooltip",
                                    "View document (opens in new window)")
                            },
                            Fields = GetFilingCabinetItems(document, sitecoreDictionaryItems)
                        };
                        filingCabinetItems.Add(filingCabinetItem);
                    }
                }
            }

            filingDataModel.FilingCabinetData = new TableData<FilingCabinetData>
            {
                Headings = GetHeadings(sitecoreDictionaryItems),
                Items = filingCabinetItems,
                Configuration = new TableConfig
                {
                    HeaderTemplateMessage = _dictionaryExtensions.Dictionary("/ShowingDocuments",
                        "Showing {start} to {end} of {rows} documents"),
                    ItemsPerPage = noOfItemsPerPage
                }
            };

            return filingDataModel;
        }

        private void GetDocumentCount(IEnumerable<Item> tabItems, AdminPlusProperty propertyDocuments, ICollection<TabItem> filingCabinetTabs)
        {
            foreach (var item in tabItems)
            {
                var tabItem = new TabItem();
                var type = _mhpRepository.GetFilingCabinetCategory(item.Fields[Templates.FilingCabinetItems.Fields.DataId].ToString());
                var filingCabinets = propertyDocuments?.FillingCabinet?.Where(q => q.Id.ToLower().Equals(type.ToLower())).ToList();

                if (filingCabinets == null)
                {
                    continue;
                }

                tabItem.Item = item;

                var propertyFilingCabinetCount = filingCabinets.Count;

                if (propertyFilingCabinetCount.Equals(0))
                {
                    tabItem.DocumentCount = propertyFilingCabinetCount.ToString();
                }
                else
                {
                    foreach (var filingCabinet in filingCabinets)
                    {
                        tabItem.DocumentCount = filingCabinet.Documents.Count.ToString();
                    }
                }
                filingCabinetTabs.Add(tabItem);
            }
        }

        private static Dictionary<string, string> GetHeadings(IDictionary<string, string> dictionaryItems)
        {
            var propertiesDictionary = new Dictionary<string, string>();

            foreach (var dictionaryItem in dictionaryItems)
            {
                propertiesDictionary.Add(dictionaryItem.Key.ReplaceAll(Foundation.BumbleBeeScSettings.Constants.Separators.Underscore, string.Empty).ToLower(), dictionaryItem.Value);
            }

            return propertiesDictionary;
        }

        private Dictionary<string, object> GetFilingCabinetItems(AdminPlusDocument data,
            IDictionary<string, string> dictionaryItems)
        {
            var propertiesNames = new List<string>();

            foreach (var tableColumnName in dictionaryItems)
            {
                propertiesNames.Add(tableColumnName.Key.ReplaceAll(Foundation.BumbleBeeScSettings.Constants.Separators.Underscore, string.Empty).ToLower());
            }

            _mhpRepository.GetIconPath(data);

            return data.GetPropertyDictionary(propertiesNames);
        }
    }
}