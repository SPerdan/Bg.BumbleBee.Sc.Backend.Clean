using BG.Feature.MyHomePlus.Models.ConstructionProgress;
using BG.Feature.MyHomePlus.Repositories;
using BG.Foundation.Dictionary.Helpers;
using BG.Foundation.JsonResults.Models.TableConfigurations;
using Sitecore.Diagnostics;
using System;
using System.Linq;

namespace BG.Feature.MyHomePlus.Services
{
    public class MhpConstructionProgressService : IMhpConstructionProgressService
    {
        private readonly IMhpRepository _mhpRepository;
        private readonly IDictionaryExtensions _dictionaryExtensions;

        public MhpConstructionProgressService(IMhpRepository mhpRepository, IDictionaryExtensions dictionaryExtensions)
        {
            _mhpRepository = mhpRepository;
            _dictionaryExtensions = dictionaryExtensions;
        }

        public ConstructionProgressFilters GetFilterValues()
        {
            try
            {
                return _mhpRepository.GetFiltersValues();
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, ex, this);
            }
            
            return new ConstructionProgressFilters();
        }

        public ITableData<ConstructionProgressArticle> GetArticles(int filterType, string filterValue, int noOfItemsPerPage, string cpId)
        {
            var items = _mhpRepository.GetArticles(filterType, filterValue, cpId).ToList();

            return new TableData<ConstructionProgressArticle>
            {
                Items = items,
                Configuration = GetConfiguration(noOfItemsPerPage)
            };
        }

        private ITableConfig GetConfiguration(int noOfItemsPerPage)
        {
            return new TableConfig
            {
                ItemsPerPage = noOfItemsPerPage,
                HeaderTemplateMessage = _dictionaryExtensions.Dictionary("/MyHomePlus/NoConstructionProgressArticles",
                        "There are no articles for your selection.") 
            };
        }
    }
}