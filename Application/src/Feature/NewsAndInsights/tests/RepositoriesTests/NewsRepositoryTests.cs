using BG.Feature.NewsAndInsights.Models;
using BG.Feature.NewsAndInsights.Repositories;
using BG.Feature.NewsAndInsights.Tests.Helpers;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using BG.Foundation.Dictionary.Helpers;
using NSubstitute;
using Sitecore.Collections;
using Sitecore.Data;
using Sitecore.Data.Items;
using Sitecore.FakeDb;
using Sitecore.FakeDb.Sites;
using Sitecore.Mvc.Presentation;
using Sitecore.Sites;
using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace BG.Feature.NewsAndInsights.Tests.RepositoriesTests
{
    public class NewsRepositoryTests : IDisposable
    {
        Db _db { get; }

        private NewsRepository _newsRepository { get; }

        public NewsRepositoryTests()
        {
            _db = new Db();

            var substituteDictionaryExtensions = Substitute.For<IDictionaryExtensions>();
            substituteDictionaryExtensions.Dictionary(Arg.Any<string>(), Arg.Any<string>()).Returns("Test");
            var substituteMediaItemExtensions = Substitute.For<IMediaItemExtensions>();
            substituteMediaItemExtensions.GetImageUrl(Arg.Any<Item>(), Arg.Any<ID>()).Returns("Test");

            _newsRepository = new NewsRepository(substituteDictionaryExtensions, substituteMediaItemExtensions);
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            // clean up code
            _db.Dispose();
        }

        [Fact]
        public void GetNewsItem_NewsSearchResultItem_ReturnsNewsItem()
        {
            //Arrange
            var siteContext = SetFakeContext();
            var newsItem = GetNewsItem();

            var dbReferencedItem = new DbItem("Item", ID.NewID)
            {
                new DbField("Text", Templates.NewsFilter.Fields.Text)
                {
                    Value = "Test"
                }
            };

            _db.Add(dbReferencedItem);

            var substituteNewsSearchResultItem = Substitute.For<INewsSearchResultItem>();
            substituteNewsSearchResultItem.GetItem().Returns(newsItem);
            substituteNewsSearchResultItem.ContentTypeId.Returns(dbReferencedItem.ID);
            substituteNewsSearchResultItem.UpdatedDate.Returns(DateTime.Now);

            using (new SiteContextSwitcher(siteContext))
            {
                //Act
                var result = _newsRepository.GetNewsItem(substituteNewsSearchResultItem);

                //Assert
                Assert.NotNull(result);
            }
        }

        [Fact]
        public void GetNewsItem_Null_ReturnsNull()
        {
            //Act
            var result = _newsRepository.GetNewsItem(null);

            //Assert
            Assert.Null(result);
        }

        [Fact]
        public void GetRssNewsFeed_Default_ReturnsModel()
        {
            // Arrange
            var dbReferencedItem = new DbItem("Item2", ID.NewID);

            var dbItem = NewsHelper.GetRssFeedItem(dbReferencedItem);

            var rootItem = new DbItem("BGTenant", new ID())
            {
                new DbItem("GroupWebsite", new ID())
                {
                    new DbField("DomainUrl", Foundation.BumbleBeeScSettings.Templates.Home.Fields.DomainUrlId)
                    {
                        Value = "dev.berkeley.local"
                    }
                }
            };

            _db.Add(dbItem);
            _db.Add(rootItem);
            _db.Add(dbReferencedItem);

            var dbSourceItem = _db.GetItem(dbItem.ID);
            var siteContext = SetFakeContext("/BGTenant/GroupWebsite");

            using (new SiteContextSwitcher(siteContext))
            using (RenderingContext.EnterContext(new Rendering { Item = dbSourceItem }))
            {
                //Act
                var result = _newsRepository.GetRssNewsFeed();

                // Assert
                Assert.NotNull(result);
            }
        }

        [Fact]
        public void GetRssNewsFeed_Default_ReturnsNull()
        {
            //Act
            var result = _newsRepository.GetRssNewsFeed();

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public void GetNewsFilter_Default_ReturnsNewsFilter()
        {
            //Arrange
            var dbNewsFilter = new DbItem("NewsFilter", ID.NewID, Templates.NewsFilter.ID)
            {
                new DbField("Text", Templates.NewsFilter.Fields.Text)
                {
                    Value = "NewsFilter"
                }
            };

            _db.Add(dbNewsFilter);

            //Act
            var result = _newsRepository.GetNewsFilter(dbNewsFilter.ID);

            //Assert
            Assert.NotNull(result);
        }

        [Fact]
        public void GetNewsFilter_Default_ReturnsNull()
        {
            //Act
            var result = _newsRepository.GetNewsFilter(ID.NewID);

            //Assert
            Assert.Null(result);
        }

        [Fact]
        public void GetAllNewsFilters_Default_ReturnsFilters()
        {
            var siteContext = SetFakeContext();
            var dbItem = NewsHelper.SetAllFilters();
            _db.Add(dbItem);

            _db.Configuration.Settings["NewsAllFiltersFolderPath"] = "/AllFilters";

            using (new SiteContextSwitcher(siteContext))
            {
                var result = _newsRepository.GetAllNewsFilters();
                Assert.NotNull(result);
            }
        }

        [Fact]
        public void GetFilters_Default_ReturnsFilters()
        {
            var siteContext = SetFakeContext();
            var dbItem = NewsHelper.SetBrandsFilters();
            _db.Add(dbItem);

            var brandsItem = _db.GetItem(dbItem.ID);

            _db.Configuration.Settings["NewsBrandsFilterFolderPath"] = "/Brands";

            using (new SiteContextSwitcher(siteContext))
            {
                var result = _newsRepository.GetFilters("NewsBrandsFilterFolderPath", Foundation.BaseTemplates.Templates.Brand.Fields.Name);
                Assert.Equal(brandsItem.GetChildren().Count, result.Count);
            }
        }

        [Fact]
        public void GetNonCorporateFilter_Default_ReturnsCategories()
        {
            var siteContext = SetFakeContext();
            var dbItem = NewsHelper.SetAllFilters();
            _db.Add(dbItem);

            var categories = SetCategoriesList();

            _db.Configuration.Settings["NewsAllFiltersFolderPath"] = "/AllFilters";

            using (new SiteContextSwitcher(siteContext))
            {
                var result = _newsRepository.GetNonCorporateFilter(categories);
                Assert.NotEmpty(result.Where(i => i.FilterId == Constants.AllFilters.NonCorporate));
            }
        }

        [Fact]
        public void IsBrand_Default_ReturnsFalse()
        {
            var siteContext = SetFakeContext();
            var dbItem = NewsHelper.SetBrandsFilters();
            _db.Add(dbItem);

            _db.Configuration.Settings["NewsBrandsFilterFolderPath"] = "/Brands";

            using (new SiteContextSwitcher(siteContext))
            {
                var result = _newsRepository.IsBrand(ID.NewID);
                Assert.False(result);
            }
        }

        [Fact]
        public void IsBrand_Default_ReturnsTrue()
        {
            var siteContext = SetFakeContext();
            var dbItem = NewsHelper.SetBrandsFilters();
            _db.Add(dbItem);

            var brands = _db.GetItem(dbItem.ID);

            _db.Configuration.Settings["NewsBrandsFilterFolderPath"] = "/Brands";

            using (new SiteContextSwitcher(siteContext))
            {
                var result = _newsRepository.IsBrand(brands.GetChildren().FirstOrDefault()?.ID);
                Assert.True(result);
            }
        }

        [Fact]
        public void IsBrand_NullBrands_ReturnsFalse()
        {
            var siteContext = SetFakeContext();
            var dbItem = NewsHelper.SetBrandsFilters();
            _db.Add(dbItem);

            _db.Configuration.Settings["NewsBrandsFilterFolderPath"] = "/test";

            using (new SiteContextSwitcher(siteContext))
            {
                var result = _newsRepository.IsBrand(ID.NewID);
                Assert.False(result);
            }
        }

        [Fact]
        public void GetSelectedNews_Default_NullPage()
        {
            var siteContext = SetFakeContext();

            using (new SiteContextSwitcher(siteContext))
            {
                var result = _newsRepository.GetSelectedNews("/test");
                Assert.Equal(Constants.AllFilters.AllBrands, result);
            }
        }

        [Fact]
        public void GetSelectedNews_Default_EmptyPageTitle()
        {
            var siteContext = SetFakeContext();

            var brandPage = NewsHelper.SetBrandOrDevelopmentPage(Templates.BrandPage.ID, "");
            _db.Add(brandPage);

            using (new SiteContextSwitcher(siteContext))
            {
                var result = _newsRepository.GetSelectedNews("/page");
                Assert.Equal(Constants.AllFilters.AllBrands, result);
            }
        }

        [Fact]
        public void GetSelectedNews_Default_ReturnsBrandFilter()
        {
            var siteContext = SetFakeContext();

            var dbItem = NewsHelper.SetBrandsFilters();
            _db.Add(dbItem);

            var brandPage = NewsHelper.SetBrandOrDevelopmentPage(Templates.BrandPage.ID, "Berkeley");
            _db.Add(brandPage);

            _db.Configuration.Settings["NewsBrandsFilterFolderPath"] = "/Brands";

            using (new SiteContextSwitcher(siteContext))
            {
                var result = _newsRepository.GetSelectedNews("/page");
                Assert.NotNull(new ID(result));
            }
        }

        [Fact]
        public void GetSelectedNews_Default_ReturnsDevelopmentFilter()
        {
            var siteContext = SetFakeContext();


            var developmentPage = NewsHelper.SetBrandOrDevelopmentPage(Templates.DevelopmentPage.ID, "Battersea Reach");
            _db.Add(developmentPage);

            var page = _db.GetItem("/sitecore/content/home/page");
            var dbItem = NewsHelper.SetDevelopmentsFilters(page.ID);
            _db.Add(dbItem);

            _db.Configuration.Settings["NewsDevelopmentsFilterFolderPath"] = "/Developments";

            using (new SiteContextSwitcher(siteContext))
            {
                var result = _newsRepository.GetSelectedNews("/page");
                Assert.NotNull(new ID(result));
            }
        }

        [Fact]
        public void GetSelectedNews_Default_ReturnsReturnsAllBrands()
        {
            var siteContext = SetFakeContext();

            var dbItem = new DbItem("Home")
            {
                new DbItem("page", ID.NewID)
            };

            _db.Add(dbItem);

            using (new SiteContextSwitcher(siteContext))
            {
                var result = _newsRepository.GetSelectedNews("/page");
                Assert.Equal(Constants.AllFilters.AllBrands, result);
            }
        }

        [Fact]
        public void GetCurrentNewsItemData_Default_ReturnsData()
        {
            // Create items
            var categoryDbItem1 =
                CreateItem("Awards", "Awards");

            var categoryDbItem2 =
                CreateItem("Community", "Community");

            var categories = $"{categoryDbItem1.ID}|{categoryDbItem2.ID}";

            var brandDbItem1 =
                CreateItem("StJames", "StJames");

            var brandDbItem2 =
                CreateItem("StEdward", "StEdward");

            var brands = $"{brandDbItem1.ID}|{brandDbItem2.ID}";

            var developmentDbItem1 =
                CreateItem("190Strand", "190Strand");

            var developmentDbItem2 =
                CreateItem("250CityRoad", "250CityRoad");

            var developments = $"{developmentDbItem1.ID}|{developmentDbItem2.ID}";

            var newsPageDbItem =
                CreateNewsPage("News page", categories: categories,
                    brands: brands, developments: developments);

            _db.Add(newsPageDbItem);

            var newsPageItem =
                _db.GetItem(newsPageDbItem.ID);

            using (new ContextItemSwitcher(newsPageItem))
            {
                // Act
                var result = _newsRepository.GetCurrentNewsItemData();

                // Assert
                Assert.NotNull(result);

                Assert.Contains(brandDbItem1.ID, result.SelectedBrands);
                Assert.Contains(brandDbItem2.ID, result.SelectedBrands);

                Assert.Contains(developmentDbItem1.ID, result.SelectedDevelopments);
                Assert.Contains(developmentDbItem2.ID, result.SelectedDevelopments);

                Assert.Contains(categoryDbItem1.ID, result.SelectedCategories);
                Assert.Contains(categoryDbItem2.ID, result.SelectedCategories);

                Assert.Equal(newsPageItem.ID, result.CurrentNewsId);

            }
        }

        private static FakeSiteContext SetFakeContext(string extraRootPath = "")
        {
            // Arrange
            return new FakeSiteContext(new StringDictionary
            {
                ["rootPath"] = "/sitecore/content" + extraRootPath,
                ["database"] = "master",
                ["name"] = "BKWebsite"
            });
        }

        private Item GetNewsItem()
        {
            var dbItem = new DbItem("Item", ID.NewID);

            var dbNewsItem = new DbItem("News Item", ID.NewID, Templates.NewsArticle.ID)
            {
                new DbField("Image", Templates.NewsArticle.Fields.ImageRequired)
                {
                    Value = dbItem.ID.ToString(),
                    Type = "ImageField"
                },
                new DbField("Page Title", Templates.CommonFields.Fields.PageTitle)
                {
                    Value = "Test"
                },
                new DbField("Preview Text Content",Templates.NewsArticle.Fields.PreviewTextContent)
                {
                    Value = "Test"
                }
            };

            _db.Add(dbItem);
            _db.Add(dbNewsItem);

            return _db.GetItem(dbNewsItem.ID);
        }

        private static List<NewsFilter> SetCategoriesList()
        {
            return new List<NewsFilter>
            {
                new NewsFilter
                {
                    FilterId = "{F69A2D71-CCEA-4539-B340-186EBAD1718C}",
                    FilterValue = "Awards"
                },
                new NewsFilter
                {
                    FilterId = "{E07A25CE-2E0E-4903-BCB2-5E4DF5D57530}",
                    FilterValue = "Climate Change"
                }
            };
        }

        private static DbItem CreateNewsPage(string name, string brands = "", string developments = "", string categories = "")
        {
            return new DbItem(name, new ID())
            {
                new DbField("Brands", Templates.NewsArticle.Fields.Brands)
                {
                    Value = brands
                },
                new DbField("Developments",  Templates.NewsArticle.Fields.Developments)
                {
                    Value = developments
                },
                new DbField("Categories", Templates.NewsArticle.Fields.Categories)
                {
                    Value = categories
                }
            };
        }

        private static DbItem CreateItem(string itemName, string title)
        {
            return new DbItem(itemName, new ID())
            {
                new DbField("Title", Templates.NewsFilter.Fields.Text)
                {
                    Value = title
                }
            };
        }
    }
}
