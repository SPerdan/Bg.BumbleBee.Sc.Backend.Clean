using BG.Feature.NewsAndInsights.Models;
using BG.Feature.NewsAndInsights.Repositories;
using BG.Feature.NewsAndInsights.Tests.SearchBase;
using BG.Foundation.Dictionary.Helpers;
using NSubstitute;
using Sitecore;
using Sitecore.Collections;
using Sitecore.ContentSearch.Utilities;
using Sitecore.Data;
using Sitecore.FakeDb;
using Sitecore.FakeDb.Sites;
using Sitecore.Sites;
using System;
using System.Collections.Generic;
using Xunit;

namespace BG.Feature.NewsAndInsights.Tests.ServicesTests
{
    public class NewsSearchServiceTests : IDisposable
    {
        private readonly Db _db;

        private DbItem DbContextItem { get; }
        private FakeSiteContext SiteContext { get; }

        private readonly IDictionaryExtensions _substituteDictionaryExtensions;
        private readonly INewsRepository _substituteNewsRepository;
        private readonly IInspirationRepository inspirationRepository;
        private readonly IBlogRepository blogRepository;

        private static readonly ID BrandId = ID.NewID;
        private static readonly ID DevelopmentId = ID.NewID;
        private static readonly ID CategoryId = ID.NewID;
        private static readonly ID TypeId = ID.NewID;

        public NewsSearchServiceTests()
        {
            _db = new Db();
            _db.Configuration.Settings["NewsRootPath"] = "/Home";
            _db.Configuration.Settings["DefaultNumberOfNewsItemsPerPage"] = "9";
            _db.Configuration.Settings["MaxNumberOfNewsItemsPerPage"] = "12";

            DbContextItem = GetContextItem();
            Context.Item = _db.GetItem(DbContextItem.ID);

            SiteContext = SetFakeContext();

            _substituteDictionaryExtensions = Substitute.For<IDictionaryExtensions>();
            _substituteDictionaryExtensions.Dictionary(Arg.Any<string>(), Arg.Any<string>()).Returns("Test");

            var allFilters = SetAllNewsFilters();

            _substituteNewsRepository = Substitute.For<INewsRepository>();
            _substituteNewsRepository.GetAllNewsFilters().Returns(allFilters);
            _substituteNewsRepository.GetFilters(Constants.SettingsItems.NewsBrandsFilterFolderPath, Foundation.BaseTemplates.Templates.Brand.Fields.Name).Returns(SetBrandsFilters(BrandId));
            _substituteNewsRepository.GetFilters(Constants.SettingsItems.NewsDevelopmentsFilterFolderPath, Templates.NewsFilter.Fields.Text)
                .Returns(SetDevelopmentsFilters(DevelopmentId));
            _substituteNewsRepository.GetFilters(Constants.SettingsItems.NewsCategoriesFilterFolderPath, Templates.NewsFilter.Fields.Text)
                .Returns(SetCategoriesFilters(CategoryId));
            _substituteNewsRepository.GetFilters(Constants.SettingsItems.NewsTypesFilterFolderPath, Templates.NewsFilter.Fields.Text)
                .Returns(SetTypesFilters(TypeId));
            _substituteNewsRepository.GetNonCorporateFilter(new List<NewsFilter>()).ReturnsForAnyArgs(SetCategoriesFilters(CategoryId));
            _substituteNewsRepository.GetNewsFilter(ID.NewID).ReturnsForAnyArgs(ReturnRandomFiler());
            inspirationRepository = Substitute.For<IInspirationRepository>();
            blogRepository = Substitute.For<IBlogRepository>();
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                _db?.Dispose();
            }
        }

        [Theory]
        [MemberData(nameof(GetNewsQuery))]
        public void SearchNews_Default_ReturnsValues(NewsQuery newsQuery, bool isBrand)
        {
            var items = GetItems();

            if (isBrand)
            {
                _substituteNewsRepository.IsBrand(ID.NewID).ReturnsForAnyArgs(true);
            }

            var siteContext = SetFakeContext();
            SetDictionaryStructure();
            using (new SiteContextSwitcher(siteContext))
            {
                var searchService =
                    new TestableNewsSearchService(_substituteNewsRepository, _substituteDictionaryExtensions, items, inspirationRepository, blogRepository);

                var result = searchService.SearchNews(newsQuery);

                Assert.NotNull(result);
            }
        }

        [Fact]
        public void SearchNews_AllBrandsAndNonCorporate_ReturnsEmpty()
        {
            var query = new NewsQuery
            {
                NoOfResults = 3,
                Page = 0,
                QueryText = "",
                SelectedNews = Constants.AllFilters.AllBrands,
                SelectedCategory = Constants.AllFilters.NonCorporate
            };
            var items = GetItems();

            var siteContext = SetFakeContext();
            SetDictionaryStructure();
            using (new SiteContextSwitcher(siteContext))
            {
                var searchService =
                    new TestableNewsSearchService(_substituteNewsRepository, _substituteDictionaryExtensions, items, inspirationRepository, blogRepository);

                var result = searchService.SearchNews(query);

                Assert.NotNull(result);
                Assert.Null(result.NewsItems);
            }
        }

        [Fact]
        public void GetDefaultSelectedNews_Default_ReturnsAllBrands()
        {
            const string dummyPath = "/news/my news item";
            _substituteNewsRepository.GetSelectedNews(dummyPath)
                .ReturnsForAnyArgs(Constants.AllFilters.AllBrands);

            var items = GetItems();

            using (new SiteContextSwitcher(SiteContext))
            {
                var searchService =
                    new TestableNewsSearchService(_substituteNewsRepository, _substituteDictionaryExtensions, items, inspirationRepository, blogRepository);

                var result = searchService.GetDefaultSelectedNews(dummyPath);

                Assert.NotNull(result);
                Assert.Equal(Constants.AllFilters.AllBrands, result);
            }
        }

        [Theory]
        [MemberData(nameof(GetRelatedNewsQuery))]
        public void SearchRelatedLatestNews_Default_ReturnsValues(NewsQuery newsQuery)
        {
            var items = GetItems();

            var siteContext = SetFakeContext();
            SetDictionaryStructure();
            using (new SiteContextSwitcher(siteContext))
            {
                var searchService = new TestableNewsSearchService(_substituteNewsRepository, _substituteDictionaryExtensions, items, inspirationRepository, blogRepository);

                var result = searchService.SearchRelatedLatestNews(newsQuery);

                Assert.NotNull(result);
            }
        }

        private DbItem GetContextItem()
        {
            var dbContextItem = new DbItem("Home", new ID());
            _db.Add(dbContextItem);

            return dbContextItem;
        }

        private static IEnumerable<NewsSearchResultItem> GetItems()
        {
            return new List<NewsSearchResultItem>
            {
                new NewsSearchResultItem
                {
                    AllTemplates = new List<string>
                    {
                        IdHelper.NormalizeGuid(Templates.NewsArticle.ID)
                    },
                    Language = "en",
                    TemplateId = Templates.NewsArticle.ID,
                    IsLatestVersion = true,
                    NewsTitle = "My news item",
                    NewsDescription = "News from the Berkeley Group Berkeley Group",
                    UpdatedDate = DateTime.Now,
                    ContentTypeId = TypeId,
                    HasBrands = false,
                    HasCategories = false,
                    HasTypes = true,
                    Categories = new List<ID> { CategoryId },
                    Brands = new List<ID> { BrandId },
                    ContentTypes = new List<ID> { TypeId },
                    Developments = new List<ID> { DevelopmentId }
                }
            };
        }

        private static Filters SetAllNewsFilters()
        {
            return new Filters
            {
                All = new List<NewsFilter>
                {
                    new NewsFilter
                    {
                        FilterId = "0",
                        FilterValue = "All News"
                    },
                    new NewsFilter
                    {
                        FilterId = "1",
                        FilterValue = "All Brands"
                    }
                },
                Categories = new List<NewsFilter>
                {
                    new NewsFilter
                    {
                        FilterId = "2",
                        FilterValue = "All Categories"
                    }
                },
                Types = new List<NewsFilter>
                {
                    new NewsFilter
                    {
                        FilterId = "3",
                        FilterValue = "All Types"
                    }
                }
            };
        }

        private static List<NewsFilter> SetBrandsFilters(ID brandId)
        {
            return new List<NewsFilter>
            {
                new NewsFilter
                {
                    FilterId = brandId.ToString(),
                    FilterValue = "Berkeley"
                }
            };
        }

        private static List<NewsFilter> SetDevelopmentsFilters(ID developmentId)
        {
            return new List<NewsFilter>
            {
                new NewsFilter
                {
                    FilterId = developmentId.ToString(),
                    FilterValue = "Battersea Reach"
                }
            };
        }

        private static NewsFilter ReturnRandomFiler()
        {
            return new NewsFilter
            {
                FilterId = ID.NewID.ToString(),
                FilterValue = "My Filter"
            };
        }

        private static List<NewsFilter> SetCategoriesFilters(ID categoryId)
        {
            return new List<NewsFilter>
            {
                new NewsFilter
                {
                    FilterId = categoryId.ToString(),
                    FilterValue = "Awards"
                },
                new NewsFilter
                {
                    FilterId = "4",
                    FilterValue = "Non-Corporate"
                }
            };
        }

        private static List<NewsFilter> SetTypesFilters(ID typeId)
        {
            return new List<NewsFilter>
            {
                new NewsFilter
                {
                    FilterId = typeId.ToString(),
                    FilterValue = "News"
                }
            };
        }

        public static IEnumerable<object[]> GetNewsQuery()
        {
            var data = new List<object[]>
            {
                new object[] { new NewsQuery
                {
                    NoOfResults = 3,
                    SelectedCategory = "2",
                    SelectedNews = "0",
                    SelectedType = "3",
                    QueryText = ""
                },
                    false
                },
                new object[] { new NewsQuery
                {
                    NoOfResults = 3,
                    SelectedCategory = "2",
                    SelectedNews = BrandId.ToString(),
                    SelectedType = "3",
                    QueryText = "test"
                },
                    true
                },
                new object[] { new NewsQuery
                {
                    NoOfResults = 3,
                    SelectedCategory = "2",
                    SelectedNews = DevelopmentId.ToString(),
                    SelectedType = "3",
                    QueryText = ""
                },
                    false
                },
                new object[] { new NewsQuery
                {
                    NoOfResults = 3,
                    SelectedCategory = CategoryId.ToString(),
                    SelectedNews = "0",
                    SelectedType = "3",
                    QueryText = ""
                },
                    false
                },
                new object[] { new NewsQuery
                {
                    NoOfResults = 3,
                    SelectedCategory = "2",
                    SelectedNews = "0",
                    SelectedType = TypeId.ToString(),
                    QueryText = ""
                },
                    false
                },
                new object[] { new NewsQuery
                {
                    NoOfResults = 3,
                    SelectedCategory = CategoryId.ToString(),
                    SelectedNews = "1",
                    SelectedType = TypeId.ToString(),
                    QueryText = ""
                },
                    false
                },
                new object[] { new NewsQuery
                {
                    NoOfResults = 3,
                    SelectedCategory = "4",
                    SelectedNews = "0",
                    SelectedType = TypeId.ToString(),
                    QueryText = ""
                },
                    false
                },
                new object[] { new NewsQuery
                    {
                        NoOfResults = 3,
                        SelectedCategory = "2",
                        SelectedNews = "1",
                        SelectedType = TypeId.ToString(),
                        QueryText = ""
                    },
                    false
                },
                new object[] { new NewsQuery
                    {
                        NoOfResults = 3,
                        SelectedCategory = CategoryId.ToString(),
                        SelectedNews = DevelopmentId.ToString(),
                        SelectedType = TypeId.ToString(),
                        QueryText = ""
                    },
                    false
                }
            };

            return data;
        }

        public static IEnumerable<object[]> GetRelatedNewsQuery()
        {
            var data = new List<object[]>
            {
                new object[] { new NewsQuery
                    {
                        NoOfResults = 5,
                        CurrentItemHasCategories = true,
                        CurrentNewsId = new ID(),
                        CurrentItemSelectedCategories = new List<ID>{ CategoryId, new ID(), new ID()}
                    },
                },

                new object[] { new NewsQuery
                    {
                        NoOfResults = 3,
                        CurrentItemHasCategories = true,
                        CurrentNewsId = new ID(),
                        CurrentItemSelectedDevelopments = new List<ID>{ DevelopmentId, new ID(), new ID()},
                        CurrentItemSelectedBrands = new List<ID>{ BrandId, new ID(), new ID()}
                    },
                },

                new object[] { new NewsQuery
                    {
                        NoOfResults = 5,
                        CurrentItemHasCategories = false,
                        CurrentNewsId = new ID(),
                        CurrentItemSelectedDevelopments = new List<ID>{ DevelopmentId, new ID(), new ID()}
                    },
                },

                new object[] { new NewsQuery
                    {
                        NoOfResults = 3,
                        CurrentItemHasCategories = false,
                        CurrentNewsId = new ID(),
                        CurrentItemSelectedBrands = new List<ID>{ BrandId, new ID(), new ID()}
                    }
                }
            };

            return data;
        }

        private void SetDictionaryStructure()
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

        private FakeSiteContext SetFakeContext()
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
