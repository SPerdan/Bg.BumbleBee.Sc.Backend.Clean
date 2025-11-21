using BG.Foundation.BumbleBeeScSettings.Models.SearchHistory;
using BG.Foundation.EntityFramework.Models;
using NSubstitute;
using Sitecore.Collections;
using Sitecore.Data;
using Sitecore.FakeDb;
using Sitecore.FakeDb.Sites;
using System;
using System.Collections.Generic;
using System.Web;

namespace BG.Feature.MyHome.Tests.Helpers
{
    public static class MyHomeHelper
    {
        public static void SetCookieOnRequest(HttpCookie bgCookie)
        {
            var httpContext = Substitute.For<HttpContextBase>();
            var request = Substitute.For<HttpRequestBase>();
            var response = Substitute.For<HttpResponseBase>();

            httpContext.Request.Returns(request);
            httpContext.Response.Returns(response);


            httpContext.Request.Cookies.Returns(new HttpCookieCollection());
            httpContext.Response.Cookies.Returns(new HttpCookieCollection());

            request.Cookies.Set(bgCookie);
            response.Cookies.Set(bgCookie);
        }

        public static IEnumerable<SearchHistoryParams> SetSearchParameters()
        {
            var searchParamsList = new List<SearchHistoryParams>();
            var searchParams = new SearchHistoryParams()
            {
                Id = 0,
                SearchPropertyType = "flat",
                SearchBedrooms = "3",
                SearchLocation = "london",
                SearchPrice = "500000",
                SearchDate = DateTime.Now.ToString()
            };

            var searchParams2 = new SearchHistoryParams()
            {
                Id = 1,
                SearchPropertyType = "all",
                SearchBedrooms = "studio",
                SearchLocation = "london",
                SearchPrice = "all",
                SearchDate = DateTime.Now.ToString()
            };
            searchParamsList.Add(searchParams);
            searchParamsList.Add(searchParams2);

            return searchParamsList;
        }

        public static IList<SavedSearches> SetSavedSearches()
        {
            return new List<SavedSearches>
            {
                new SavedSearches()
                {
                    PropertyType = "flat",
                    Bedrooms = 3,
                    SearchText = "london",
                    Price = "500000",
                    DateCreated = DateTime.Now,
                    Alerts = true
                },
                new SavedSearches()
                {
                    PropertyType = "flat",
                    Bedrooms = 3,
                    SearchText = "london",
                    Price = "500000",
                    DateCreated = DateTime.Now,
                    Alerts = false
                }
            };
        }

        public static void SetDictionaryStructure(Db _db)
        {
            var dbStructure =
                new DbItem("BGTenant", new ID())
                {
                    new DbItem("GroupWebsite", new ID())
                    {
                        new DbItem("Home", new ID())
                        {
                            new DbItem("Data", new ID())
                            {
                                new DbItem("Dictionary", new ID())
                            }
                        }
                    }
                };

            _db.Add(dbStructure);
        }

        public static FakeSiteContext SetFakeContext()
        {
            return new FakeSiteContext(new StringDictionary()
            {
                ["rootPath"] = "/sitecore/content",
                ["database"] = "master",
                ["dictionaryPath"] = "/sitecore/content/BGTenant/GroupWebsite/Home/Data/Dictionary"
            });
        }
    }
}
