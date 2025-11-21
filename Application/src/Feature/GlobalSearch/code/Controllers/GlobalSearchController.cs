using BG.Feature.GlobalSearch.Models;
using BG.Feature.GlobalSearch.Services;
using BG.Foundation.Dictionary.Helpers;
using BG.Foundation.JsonResults.Controllers;
using Sitecore.Diagnostics;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text.RegularExpressions;
using System.Web.Mvc;

namespace BG.Feature.GlobalSearch.Controllers
{
    public class GlobalSearchController : JsonController
    {
        private readonly IGlobalSearchService _globalSearchService;
        private IDictionaryExtensions _dictionaryExtensions { get; }

        public GlobalSearchController(IGlobalSearchService globalSearchService, IDictionaryExtensions dictionaryExtensions)
        {
            _globalSearchService = globalSearchService;
            _dictionaryExtensions = dictionaryExtensions;
        }

        public JsonResult Search(string queryString, int page = 1)
        {
            try
            {
                GlobalSearchItems results;

                if (string.IsNullOrWhiteSpace(queryString))
                {
                    var dictionaryParams = new object[] { "", 0 };
                    results = new GlobalSearchItems
                    {
                        Items = new List<GlobalSearchItem>(),
                        SelectedPage = page,
                        TotalNoOfItems = 0,
                        ButtonText = _dictionaryExtensions.Dictionary("/ReadMore", "Read More"),
                        SearchResultsEmpty = _dictionaryExtensions.Dictionary("/GlobalSearchNoSearchTerm", "Please enter your search terms."),
                        SearchResultsMatches = _dictionaryExtensions.Dictionary(dictionaryParams, "/GlobalSearchWithResults", "Your search for <span class='font--default--bold'> {0} </span> has returned {1} matches. These are displayed in order of relevancy as shown by the bar on the right."),
                        SearchResultsNoMatches = _dictionaryExtensions.Dictionary(dictionaryParams, "/GlobalSearchNoResults", "Your search for <span class='font--default--bold'> {0} </span> has returned {1} matches."),
                        QueryString = string.Empty
                    };
                }
                else
                {
                    var newQueryString = WebUtility.HtmlDecode(Regex.Replace(queryString, "<[^>]*(>|$)", string.Empty));

                    if (page == 0)
                    {
                        page = 1;
                    }

                    var globalSearchResults = GlobalSearch(newQueryString, page);

                    var totalResults = globalSearchResults?.TotalNumberResults ?? 0;
                    var dictionaryParams = new object[] { newQueryString, totalResults.ToString() };

                    results = new GlobalSearchItems
                    {
                        Items = globalSearchResults != null ? globalSearchResults.GlobalSearchItems : new List<GlobalSearchItem>(),
                        SelectedPage = page,
                        TotalNoOfItems = totalResults,
                        ButtonText = _dictionaryExtensions.Dictionary("/ReadMore", "Read More"),
                        SearchResultsEmpty = _dictionaryExtensions.Dictionary("/GlobalSearchNoSearchTerm", "Please enter your search terms."),
                        SearchResultsMatches = _dictionaryExtensions.Dictionary(dictionaryParams, "/GlobalSearchWithResults", "Your search for <span class='font--default--bold'> {0} </span> has returned {1} matches. These are displayed in order of relevancy as shown by the bar on the right."),
                        SearchResultsNoMatches = _dictionaryExtensions.Dictionary(dictionaryParams, "/GlobalSearchNoResults", "Your search for <span class='font--default--bold'> {0} </span> has returned {1} matches."),
                        QueryString = newQueryString
                    };
                }

                return JsonSuccess(results);
            }
            catch (Exception ex)
            {
                Log.Error($"{ex.Message}", ex, typeof(GlobalSearchController));
                return JsonFailure();
            }
        }

        private GlobalSearchResults GlobalSearch(string queryString, int page)
        {
            int.TryParse(Sitecore.Configuration.Settings.GetSetting("GlobalSearchNoOfItemsPerPage"), out var noOfItems);
            var query = new GlobalSearchQuery
            {
                Page = page,
                QueryText = queryString,
                NoOfResults = noOfItems
            };

            return _globalSearchService.SearchGlobalItems(query);
        }
    }
}