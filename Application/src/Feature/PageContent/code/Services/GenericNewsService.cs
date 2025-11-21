

using BG.Feature.PageContent.Models;
using BG.Feature.PageContent.Repositories;
using BG.Foundation.Dictionary.Helpers;
using BG.Foundation.JsonResults.Models.TableConfigurations;
using Sitecore.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BG.Feature.PageContent.Services
{
    public class GenericNewsService : IGenericNewsService
    {
        private readonly IPageContentRepository _pageContentRepository;

        private readonly IDictionaryExtensions _dictionaryExtensions;

        public GenericNewsService(IPageContentRepository pageContentRepository, IDictionaryExtensions dictionaryExtensions)
        {
            _pageContentRepository = pageContentRepository;
            _dictionaryExtensions = dictionaryExtensions;
        }

        public GenericNews GetGenericNews(string filterTag, int noOfItemsPerPage)
        {
            try
            {
                var newsArticleItems = _pageContentRepository.GetGenericNewsArticleItems().ToList();

                var genericNewsItemsDate = _pageContentRepository.GetGenericNewsArticleItemsDate(newsArticleItems, filterTag).ToList();

                return new GenericNews()
                {
                    News = genericNewsItemsDate,
                    Configuration = GetConfiguration(noOfItemsPerPage, genericNewsItemsDate.Count > 0)
                };
            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, ex, this);
            }

            return null;
        }

        public IEnumerable<string> GetGenericNewsTags()
        {
            var newsArticleItems = _pageContentRepository.GetGenericNewsArticleItems().ToList();

            return _pageContentRepository.GetGenericNewsTags(newsArticleItems);
        }

        private ITableConfig GetConfiguration(int noOfItemsPerPage, bool hasItems)
        {
            return new TableConfig()
            {
                ItemsPerPage = noOfItemsPerPage,
                HeaderTemplateMessage = hasItems ? null :
                    _dictionaryExtensions.Dictionary("/NoGenericNewsMessage",
                "No generic news available")
            };
        }
    }
}