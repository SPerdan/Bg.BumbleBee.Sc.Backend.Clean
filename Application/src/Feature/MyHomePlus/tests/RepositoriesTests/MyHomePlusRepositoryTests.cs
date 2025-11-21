using BG.Feature.MyHomePlus.Repositories;
using BG.Feature.MyHomePlus.Tests.Helpers;
using BG.Foundation.AzureSearch.Models.PropertiesSearch;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using BG.Foundation.Dictionary.Helpers;
using BG.Foundation.ExternalWebAPI.Models;
using BG.Foundation.ExternalWebAPI.Services;
using BG.Foundation.SessionManager.Services;
using NSubstitute;
using Sitecore;
using Sitecore.Collections;
using Sitecore.Data;
using Sitecore.FakeDb;
using Sitecore.FakeDb.Sites;
using Sitecore.Mvc.Presentation;
using Sitecore.Sites;
using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace BG.Feature.MyHomePlus.Tests.RepositoriesTests
{
    public class MyHomePlusRepositoryTests : IDisposable
    {
        private readonly Db _db;
        private readonly IDictionaryExtensions _substituteDictionaryExtensions;
        private readonly MhpRepository _mhpRepository;
        private readonly IAdminPlusPropertyService _substituteAdminPlusPropertyService;
        private readonly ISessionManagerService _substituteSessionManagerService;

        public MyHomePlusRepositoryTests()
        {
            _db = new Db();
            _db.Configuration.Settings["PropertyPurchaseStatusesPath"] = "/sitecore/content/PropertyPurchaseStatus";
            _substituteDictionaryExtensions = Substitute.For<IDictionaryExtensions>();
            var substituteMediaItemExtensions = Substitute.For<IMediaItemExtensions>();
            _substituteAdminPlusPropertyService = Substitute.For<IAdminPlusPropertyService>();
            _substituteSessionManagerService = Substitute.For<ISessionManagerService>();

            _substituteDictionaryExtensions.Dictionary("/MyHomePlus/AllFilter", "All").Returns("All");
            _mhpRepository = new MhpRepository(substituteMediaItemExtensions, _substituteDictionaryExtensions,
                _substituteAdminPlusPropertyService, _substituteSessionManagerService);
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!disposing || _db == null)
            {
                return;
            }
            _db.Dispose();
        }

        #region PropertiesList
        [Fact]
        public void GetHeadings_Default_ReturnsValues()
        {
            var expectedValues = new Dictionary<string, string>
            {
                {"propertynumber", "No."},
                {"propertyprice", "Price"}
            };
            var headings = new Dictionary<string, string>
            {
                {"property_number", "No."},
                {"property_price", "Price"}
            };
            _substituteDictionaryExtensions.DictionaryItems("/dictionaryPath").ReturnsForAnyArgs(headings);

            var result = _mhpRepository.GetHeadings("/dictionaryPath");

            Assert.NotNull(result);
            Assert.Equal(expectedValues, result);
        }

        [Fact]
        public void GetPropertiesData_NoDevelopmentItem_ReturnsEmpty()
        {
            var result = _mhpRepository.GetPropertiesData(ID.NewID, new Dictionary<string, string>(), new List<UserProperty>(), new List<PropertySearchResultItem>());

            Assert.Empty(result);
        }

        [Fact]
        public void GetPropertiesData_Default_ReturnsNoDuplicateValue()
        {
            const string propertyPlotCode = "P002";
            const string propertySiteCode = "A123";
            const string propertyUrl = "/my-home/developments/properties";
            var headings = new Dictionary<string, string>
            {
                {"propertynumber", "No."}
            };
            _db.Configuration.Settings["OptionsAndChoicesPageItemPath"] = "/sitecore/content/options";
            _db.Configuration.Settings["UpgradesItemPath"] = "/sitecore/content/upgrades";
            _db.Configuration.Settings["LivingGuideItemPath"] = "/sitecore/content/livingGuide";
            _db.Configuration.Settings["BuyingGuideItemPath"] = "/sitecore/content/buyingGuide";

            var devId = ID.NewID;
            var dbDevItem = new DbItem("Development", devId)
            {
                new DbField("Page Title", Templates.Pages.MyHomePlusDevelopmentPage.Fields.PageTitle)
                {
                    Value = "Development Title"
                },
                new DbItem("Property", ID.NewID, Foundation.BaseTemplates.Templates.MyHomePlusPages.MyHomePlusPropertyPage)
                {
                    new DbField("Plot Code", Foundation.BaseTemplates.Templates.MyHomePlusProperty.Fields.PlotCode)
                    {
                        Value = propertyPlotCode
                    },
                    new DbField("Site Code", Foundation.BaseTemplates.Templates.MyHomePlusProperty.Fields.SiteCode)
                    {
                        Value = propertySiteCode
                    }
                },
                new DbItem("Options", ID.NewID, Foundation.BaseTemplates.Templates.MyHomePlusPages.MyHomePlusOptionsAndChoicesPage)

            };
            var dbOptionsItem = new DbItem("options", ID.NewID,
                Foundation.BaseTemplates.Templates.MyHomePlusPages.MyHomePlusOptionsAndChoicesPage);

            var dbUpgradesItem = new DbItem("upgrades", ID.NewID,
                Foundation.BaseTemplates.Templates.MyHomePlusPages.MyHomePlusUpgradesPage);

            var dbLivingGuideItem = new DbItem("livingGuide", ID.NewID,
                Foundation.BaseTemplates.Templates.MyHomePlusPages.MyHomePlusPropertyDetailsPage);

            var dbBuyingGuideItem = new DbItem("buyingGuide", ID.NewID,
                Foundation.BaseTemplates.Templates.MyHomePlusPages.MyHomePlusPropertyDetailsPage);

            _db.Add(dbOptionsItem);
            _db.Add(dbUpgradesItem);
            _db.Add(dbLivingGuideItem);
            _db.Add(dbBuyingGuideItem);
            _db.Add(dbDevItem);

            var userProperties = new List<UserProperty>
            {
                new UserProperty
                {
                    ContractSalesPrice = "75000",
                    DevelopmentId = Guid.NewGuid(),
                    EstBuildCompletionDate = DateTime.Now.AddMonths(3),
                    FinancePlotNumber = propertyPlotCode,
                    MarketingPlotNumber = "MP002",
                    NoOfBedrooms = "2",
                    PurchaseId = Guid.NewGuid(),
                    PurchaseStatus = 614020002,
                    SiteCode = propertySiteCode
                }
            };

            var searchProperties = new List<PropertySearchResultItem>
            {
                new PropertySearchResultItem
                {
                    PlotCode = propertyPlotCode,
                    SiteCode = propertySiteCode,
                    MarketingNumber = "M0001",
                    Url = propertyUrl
                },
                new PropertySearchResultItem
                {
                    PlotCode = propertyPlotCode,
                    SiteCode = propertySiteCode,
                    MarketingNumber = "M0002",
                    Url = propertyUrl
                },
                new PropertySearchResultItem // Duplicated item
                {
                    PlotCode = propertyPlotCode,
                    SiteCode = propertySiteCode,
                    MarketingNumber = "M0002",
                    Url = propertyUrl
                }
            };

            SetPropertyStatuses();

            var dictionaryParams = new object[] { "P002", "Development Title" };
            _substituteDictionaryExtensions.Dictionary(dictionaryParams, "/MyHomePlusPropertiesList/ViewProperty",
                "View property").ReturnsForAnyArgs("View property P002 at DevelopmentTitle");

            using (new SiteContextSwitcher(GetSiteContext()))
            {
                var result = _mhpRepository.GetPropertiesData(devId, headings, userProperties, searchProperties);
                Assert.NotNull(result);
                Assert.Equal(2, result.Count());
            }
        }

        [Fact]
        public void GetPropertiesData_NoProperties_ReturnsEmpty()
        {
            var devId = ID.NewID;
            var dbDevItem = new DbItem("Development", devId)
            {
                new DbItem("Some Item", ID.NewID)
            };
            _db.Add(dbDevItem);

            var result = _mhpRepository.GetPropertiesData(devId, new Dictionary<string, string>(), new List<UserProperty>(), new List<PropertySearchResultItem>());

            Assert.Empty(result);
        }

        [Fact]
        public void GetPropertiesData_Default_ReturnsValue()
        {
            const string propertyPlotCode = "P002";
            const string propertySiteCode = "A123";
            const string propertyUrl = "/my-home/developments/properties";
            var headings = new Dictionary<string, string>
            {
                {"propertynumber", "No."}
            };
            _db.Configuration.Settings["OptionsAndChoicesPageItemPath"] = "/sitecore/content/options";
            _db.Configuration.Settings["UpgradesItemPath"] = "/sitecore/content/upgrades";
            _db.Configuration.Settings["LivingGuideItemPath"] = "/sitecore/content/livingGuide";
            _db.Configuration.Settings["BuyingGuideItemPath"] = "/sitecore/content/buyingGuide";

            var devId = ID.NewID;
            var dbDevItem = new DbItem("Development", devId)
            {
                new DbField("Page Title", Templates.Pages.MyHomePlusDevelopmentPage.Fields.PageTitle)
                {
                    Value = "Development Title"
                },
                new DbItem("Property", ID.NewID, Foundation.BaseTemplates.Templates.MyHomePlusPages.MyHomePlusPropertyPage)
                {
                    new DbField("Plot Code", Foundation.BaseTemplates.Templates.MyHomePlusProperty.Fields.PlotCode)
                    {
                        Value = propertyPlotCode
                    },
                    new DbField("Site Code", Foundation.BaseTemplates.Templates.MyHomePlusProperty.Fields.SiteCode)
                    {
                        Value = propertySiteCode
                    }
                },
                new DbItem("Options", ID.NewID, Foundation.BaseTemplates.Templates.MyHomePlusPages.MyHomePlusOptionsAndChoicesPage)

            };
            var dbOptionsItem = new DbItem("options", ID.NewID,
                Foundation.BaseTemplates.Templates.MyHomePlusPages.MyHomePlusOptionsAndChoicesPage);

            var dbUpgradesItem = new DbItem("upgrades", ID.NewID,
                Foundation.BaseTemplates.Templates.MyHomePlusPages.MyHomePlusUpgradesPage);

            var dbLivingGuideItem = new DbItem("livingGuide", ID.NewID,
                Foundation.BaseTemplates.Templates.MyHomePlusPages.MyHomePlusPropertyDetailsPage);

            var dbBuyingGuideItem = new DbItem("buyingGuide", ID.NewID,
                Foundation.BaseTemplates.Templates.MyHomePlusPages.MyHomePlusPropertyDetailsPage);

            _db.Add(dbOptionsItem);
            _db.Add(dbUpgradesItem);
            _db.Add(dbLivingGuideItem);
            _db.Add(dbBuyingGuideItem);
            _db.Add(dbDevItem);

            var userProperties = new List<UserProperty>
            {
                new UserProperty
                {
                    ContractSalesPrice = "75000",
                    DevelopmentId = Guid.NewGuid(),
                    EstBuildCompletionDate = DateTime.Now.AddMonths(3),
                    FinancePlotNumber = propertyPlotCode,
                    MarketingPlotNumber = "MP002",
                    NoOfBedrooms = "2",
                    PurchaseId = Guid.NewGuid(),
                    PurchaseStatus = 614020002,
                    SiteCode = propertySiteCode
                }
            };

            var searchProperties = new List<PropertySearchResultItem>
            {
                new PropertySearchResultItem
                {
                    PlotCode = propertyPlotCode,
                    SiteCode = propertySiteCode,
                    Url = propertyUrl
                }
            };

            SetPropertyStatuses();

            var dictionaryParams = new object[] { "P002", "Development Title" };
            _substituteDictionaryExtensions.Dictionary(dictionaryParams, "/MyHomePlusPropertiesList/ViewProperty",
                "View property").ReturnsForAnyArgs("View property P002 at DevelopmentTitle");

            var siteContext = GetSiteContext();

            using (new SiteContextSwitcher(siteContext))
            {
                var result = _mhpRepository.GetPropertiesData(devId, headings, userProperties, searchProperties);

                var properties = result.ToList();
                Assert.Single(properties);
                Assert.Equal(propertyUrl, properties.FirstOrDefault()?.Button.Url);
            }
        }

        private void SetPropertyStatuses()
        {
            var propertyStatusesFolder = new DbItem("PropertyPurchaseStatus")
            {
                new DbItem("ReservedAp")
                {
                    new DbField("Value", Foundation.BaseTemplates.Templates.SettingItemMultipleValues.Fields.SettingValue)
                    {
                        Value = "614020001"
                    },
                    new DbField("Text", Foundation.BaseTemplates.Templates.SettingItemMultipleValues.Fields.SettingText)
                    {
                        Value = "ReservedAp"
                    }
                },
                new DbItem("Reserved")
                {
                    new DbField("Value", Foundation.BaseTemplates.Templates.SettingItemMultipleValues.Fields.SettingValue)
                    {
                        Value = "614020002"
                    },
                    new DbField("Text", Foundation.BaseTemplates.Templates.SettingItemMultipleValues.Fields.SettingText)
                    {
                        Value = "Reserved"
                    }
                },
                new DbItem("Exchanged")
                {
                    new DbField("Value", Foundation.BaseTemplates.Templates.SettingItemMultipleValues.Fields.SettingValue)
                    {
                        Value = "614020005"
                    },
                    new DbField("Text", Foundation.BaseTemplates.Templates.SettingItemMultipleValues.Fields.SettingText)
                    {
                        Value = "Exchanged"
                    }
                },
                new DbItem("Completed")
                {
                    new DbField("Value", Foundation.BaseTemplates.Templates.SettingItemMultipleValues.Fields.SettingValue)
                    {
                        Value = "614020006"
                    },
                    new DbField("Text", Foundation.BaseTemplates.Templates.SettingItemMultipleValues.Fields.SettingText)
                    {
                        Value = "Completed"
                    }
                }
            };

            _db.Add(propertyStatusesFolder);
        }

        #endregion

        #region ConstructionProgress
        [Fact]
        public void GetFiltersValues_NoContextItem_ReturnsEmpty()
        {
            var dbItem = new DbItem("item", ID.NewID);
            Context.Item = _db.GetItem(dbItem.ID);
            var result = _mhpRepository.GetFiltersValues();

            Assert.NotNull(result);
            Assert.Null(result.FilterValues);
        }

        [Fact]
        public void GetFilterValues_NullTargetItem_ReturnsEmpty()
        {
            var dbConstructionProgressPage = new DbItem("ConstructionProgress", ID.NewID, Templates.ConstructionProgressPage.ID)
            {
                new DbField("Filter By", Templates.ConstructionProgressPage.Fields.FilterArticlesBy)
                {
                    Value = ID.NewID.ToString()
                }
            };

            _db.Add(dbConstructionProgressPage);

            var siteContext = GetSiteContext();
            using (new SiteContextSwitcher(siteContext))
            {
                Context.Item = _db.GetItem(dbConstructionProgressPage.ID);

                var result = _mhpRepository.GetFiltersValues();
                Assert.NotNull(result);
                Assert.NotNull(result.FilterValues);
            }
        }

        [Fact]
        public void GetFilterValues_PhaseFilters_ReturnsValues()
        {
            var phaseId = ID.NewID;
            var dbFilter = GetFilterBy("0");
            var dbConstructionProgressPage = new DbItem("ConstructionProgress", ID.NewID, Templates.ConstructionProgressPage.ID)
            {
                new DbField("Filter By", Templates.ConstructionProgressPage.Fields.FilterArticlesBy)
                {
                    Value = dbFilter.ID.ToString()
                },
                new DbItem("Phases", ID.NewID)
                {
                    new DbItem("Phase1", phaseId)
                    {
                        new DbField("Text", Foundation.BaseTemplates.Templates.Base.SingleText)
                        {
                            Value = "Phase 1"
                        }
                    }
                },
                new DbItem("2021", ID.NewID, Foundation.BaseTemplates.Templates.Folders.ConstructionProgressArticleYearFolder)
                {
                    new DbItem("Article1", ID.NewID, Foundation.BaseTemplates.Templates.MyHomePlusPages.MyHomePlusConstructionProgressArticlePage)
                    {
                        new DbField("Article Phase", Templates.ConstructionProgressArticle.Fields.ArticlePhase)
                        {
                            Value = phaseId.ToString()
                        }
                    }
                }
            };
            _db.Add(dbFilter);
            _db.Add(dbConstructionProgressPage);
            Context.Item = _db.GetItem(dbConstructionProgressPage.ID);
            var fakeSiteContext = GetSiteContext();

            using (new SiteContextSwitcher(fakeSiteContext))
            {
                var result = _mhpRepository.GetFiltersValues();

                Assert.NotNull(result);
                Assert.NotEmpty(result.FilterValues);
                Assert.Equal(2, result.FilterValues.Count());
            }
        }

        [Fact]
        public void GetFilterValues_MonthFilters_ReturnsValues()
        {
            var dbFilter = GetFilterBy("2");
            var dbConstructionProgressPage = new DbItem("ConstructionProgress", ID.NewID, Templates.ConstructionProgressPage.ID)
            {
                new DbField("Filter By", Templates.ConstructionProgressPage.Fields.FilterArticlesBy)
                {
                    Value = dbFilter.ID.ToString()
                },
                new DbItem("2021", ID.NewID, Foundation.BaseTemplates.Templates.Folders.ConstructionProgressArticleYearFolder)
                {
                    new DbItem("Article1", ID.NewID, Foundation.BaseTemplates.Templates.MyHomePlusPages.MyHomePlusConstructionProgressArticlePage)
                    {
                        new DbField("Article Date", Templates.ConstructionProgressArticle.Fields.ArticleDate)
                        {
                            Value = "20210409T131600Z"
                        }
                    }
                }
            };
            _db.Add(dbFilter);
            _db.Add(dbConstructionProgressPage);
            Context.Item = _db.GetItem(dbConstructionProgressPage.ID);
            var fakeSiteContext = GetSiteContext();

            using (new SiteContextSwitcher(fakeSiteContext))
            {
                var result = _mhpRepository.GetFiltersValues();

                Assert.NotNull(result);
                Assert.NotEmpty(result.FilterValues);
                Assert.Equal(2, result.FilterValues.Count());
            }
        }

        [Theory]
        [MemberData(nameof(GetArticles))]
        public void GetFilterValues_QuarterFilters_ReturnsValues(DbItem articleItem)
        {
            var dbFilter = GetFilterBy("3");
            var dbConstructionProgressPage = new DbItem("ConstructionProgress", ID.NewID, Templates.ConstructionProgressPage.ID)
            {
                new DbField("Filter By", Templates.ConstructionProgressPage.Fields.FilterArticlesBy)
                {
                    Value = dbFilter.ID.ToString()
                },
                new DbItem("2021", ID.NewID, Foundation.BaseTemplates.Templates.Folders.ConstructionProgressArticleYearFolder)
                {
                    articleItem
                }
            };

            _db.Add(dbFilter);
            _db.Add(dbConstructionProgressPage);
            Context.Item = _db.GetItem(dbConstructionProgressPage.ID);
            var fakeSiteContext = GetSiteContext();

            using (new SiteContextSwitcher(fakeSiteContext))
            {
                var result = _mhpRepository.GetFiltersValues();

                Assert.NotNull(result);
                Assert.NotEmpty(result.FilterValues);
            }
        }

        [Fact]
        public void GetFilterValues_YearsFilters_ReturnsValues()
        {
            var dbFilter = GetFilterBy("1");
            var dbConstructionProgressPage = new DbItem("ConstructionProgress", ID.NewID, Templates.ConstructionProgressPage.ID)
            {
                new DbField("Filter By", Templates.ConstructionProgressPage.Fields.FilterArticlesBy)
                {
                    Value = dbFilter.ID.ToString()
                },
                new DbItem("2021", ID.NewID, Foundation.BaseTemplates.Templates.Folders.ConstructionProgressArticleYearFolder)
                {
                    new DbItem("Article1", ID.NewID,
                        Foundation.BaseTemplates.Templates.MyHomePlusPages.MyHomePlusConstructionProgressArticlePage)
                }
            };

            _db.Add(dbFilter);
            _db.Add(dbConstructionProgressPage);
            Context.Item = _db.GetItem(dbConstructionProgressPage.ID);

            var result = _mhpRepository.GetFiltersValues();

            Assert.NotNull(result);
            Assert.NotEmpty(result.FilterValues);
            Assert.Equal(2, result.FilterValues.Count());
        }

        [Theory]
        [MemberData(nameof(GetFilterTypes))]
        public void GetFilterValues_WithFiltersAndNoArticles_ReturnsEmpty(DbItem filterType)
        {
            var phaseId = ID.NewID;
            _db.Add(filterType);

            var dbConstructionProgressPage = new DbItem("ConstructionProgress", ID.NewID, Templates.ConstructionProgressPage.ID)
            {
                new DbField("Filter By", Templates.ConstructionProgressPage.Fields.FilterArticlesBy)
                {
                    Value = filterType.ID.ToString()
                },
                new DbItem("Phases", ID.NewID)
                {
                    new DbItem("Phase1", phaseId)
                    {
                        new DbField("Text", Foundation.BaseTemplates.Templates.Base.SingleText)
                        {
                            Value = "Phase 1"
                        }
                    }
                }
            };

            _db.Add(dbConstructionProgressPage);
            Context.Item = _db.GetItem(dbConstructionProgressPage.ID);

            _substituteDictionaryExtensions.Dictionary("/MyHomePlus/AllFilter", "All").Returns("All");
            var fakeSiteContext = GetSiteContext();

            using (new SiteContextSwitcher(fakeSiteContext))
            {
                var result = _mhpRepository.GetFiltersValues();

                Assert.NotNull(result);
                Assert.NotEmpty(result.FilterValues);
            }
        }

        [Fact]
        public void GetArticles_WrongContextItem_ReturnsEmpty()
        {
            var itemId = ID.NewID;
            var dbItem = new DbItem("Item", itemId);
            _db.Add(dbItem);
            Context.Item = _db.GetItem(ID.NewID);
            var fakeSiteContext = GetSiteContext();

            using (new SiteContextSwitcher(fakeSiteContext))
            {
                var result = _mhpRepository.GetArticles(0, "test", itemId.ToString());

                Assert.NotNull(result);
                Assert.Equal(itemId, Context.Item.ID);
            }
        }

        [Fact]
        public void GetArticles_PreviewMode_ReturnsContextItem()
        {
            var itemId = ID.NewID;
            var dbItem = new DbItem("Item", itemId);
            _db.Add(dbItem);
            Context.Item = _db.GetItem(ID.NewID);
            var fakeSiteContext = new FakeSiteContext(
                new StringDictionary
                {
                    {"enableWebEdit", "true"},
                    {"masterDatabase", "master"},
                    {"enablePreview", "true" }
                });
            using (new SiteContextSwitcher(fakeSiteContext))
            {
                Context.Site.SetDisplayMode(DisplayMode.Preview, DisplayModeDuration.Remember);
                Assert.True(Context.PageMode.IsPreview);
                var result = _mhpRepository.GetArticles(0, "test", itemId.ToString());

                Assert.NotNull(result);
                Assert.NotNull(Context.Item);
                Assert.Equal(itemId, Context.Item.ID);
            }
        }

        [Theory]
        [MemberData(nameof(GetItems))]
        public void GetArticles_Default_ReturnsValues(DbItem dbFilter, int filterType, string filterValue)
        {
            var dbPhaseId = ID.NewID;
            var dbConstructionProgressId = ID.NewID;
            var dbConstructionProgressPage = new DbItem("ConstructionProgress", dbConstructionProgressId, Templates.ConstructionProgressPage.ID)
            {
                new DbField("Filter By", Templates.ConstructionProgressPage.Fields.FilterArticlesBy)
                {
                    Value = dbFilter.ID.ToString()
                },
                new DbItem("Phases", ID.NewID)
                {
                    new DbItem("Phase1", dbPhaseId)
                    {
                        new DbField("Text", Foundation.BaseTemplates.Templates.Base.SingleText)
                        {
                            Value = "Phase 1"
                        }
                    }
                },
                new DbItem("2021", ID.NewID, Foundation.BaseTemplates.Templates.Folders.ConstructionProgressArticleYearFolder)
                {
                    new DbItem("Article1", ID.NewID, Foundation.BaseTemplates.Templates.MyHomePlusPages.MyHomePlusConstructionProgressArticlePage)
                    {
                        new DbField("Article Date", Templates.ConstructionProgressArticle.Fields.ArticleDate)
                        {
                            Value = "20210409T131600Z"
                        },
                        new DbField("Article Phase", Templates.ConstructionProgressArticle.Fields.ArticlePhase)
                        {
                            Value = filterValue
                        },
                        new DbField("Title", Templates.ConstructionProgressArticle.Fields.PageTitle)
                        {
                            Value = "Article 1"
                        },
                        new DbField("Description", Templates.ConstructionProgressArticle.Fields.Description)
                        {
                            Value = "description text"
                        },
                        new DbField("Image", Templates.ConstructionProgressArticle.Fields.Image)
                    }
                }
            };

            _db.Add(dbFilter);
            _db.Add(dbConstructionProgressPage);

            Context.Item = _db.GetItem(dbConstructionProgressId);

            _substituteDictionaryExtensions.Dictionary("/MyHomePlus/ViewProgress", "View Progress")
                .Returns("View Progress");

            var result = _mhpRepository.GetArticles(filterType, filterValue, dbConstructionProgressId.ToString());

            Assert.NotNull(result);
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void GetArticles_NoFilterValue_ReturnsAllArticles(bool isPreviewMode)
        {
            var dbConstructionProgressId = ID.NewID;
            var dbConstructionProgressPage = new DbItem("ConstructionProgress", dbConstructionProgressId, Templates.ConstructionProgressPage.ID)
            {
                new DbField("Filter By", Templates.ConstructionProgressPage.Fields.FilterArticlesBy)
                {
                    Value = ID.NewID.ToString()
                },
                new DbItem("2021", ID.NewID, Foundation.BaseTemplates.Templates.Folders.ConstructionProgressArticleYearFolder)
                {
                    new DbItem("Article1", ID.NewID, Foundation.BaseTemplates.Templates.MyHomePlusPages.MyHomePlusConstructionProgressArticlePage)
                    {
                        new DbField("Article Date", Templates.ConstructionProgressArticle.Fields.ArticleDate)
                        {
                            Value = "20210409T131600Z"
                        },
                        new DbField("Article Phase", Templates.ConstructionProgressArticle.Fields.ArticlePhase)
                        {
                            Value = ID.NewID.ToString()
                        },
                        new DbField("Title", Templates.ConstructionProgressArticle.Fields.PageTitle)
                        {
                            Value = "Article 1"
                        },
                        new DbField("Description", Templates.ConstructionProgressArticle.Fields.Description)
                        {
                            Value = "description text"
                        },
                        new DbField("Image", Templates.ConstructionProgressArticle.Fields.Image)
                    },
                    new DbItem("Article2", ID.NewID, Foundation.BaseTemplates.Templates.MyHomePlusPages.MyHomePlusConstructionProgressArticlePage)
                    {
                        new DbField("Article Date", Templates.ConstructionProgressArticle.Fields.ArticleDate)
                        {
                            Value = "20210115T131600Z"
                        },
                        new DbField("Article Phase", Templates.ConstructionProgressArticle.Fields.ArticlePhase)
                        {
                            Value = ID.NewID.ToString()
                        },
                        new DbField("Title", Templates.ConstructionProgressArticle.Fields.PageTitle)
                        {
                            Value = "Article 2"
                        },
                        new DbField("Description", Templates.ConstructionProgressArticle.Fields.Description)
                        {
                            Value = "description text for article 2"
                        },
                        new DbField("Image", Templates.ConstructionProgressArticle.Fields.Image)
                    }
                }
            };

            _db.Add(dbConstructionProgressPage);

            Context.Item = _db.GetItem(dbConstructionProgressId);

            _substituteDictionaryExtensions.Dictionary("/MyHomePlus/ViewProgress", "View Progress")
                .Returns("View Progress");

            var fakeSiteContext = !isPreviewMode ? GetSiteContext() : new FakeSiteContext(
                new StringDictionary
                {
                    {"enableWebEdit", "true"},
                    {"masterDatabase", "master"},
                    {"enablePreview", "true" }
                });

            using (new SiteContextSwitcher(fakeSiteContext))
            {
                if (isPreviewMode)
                {
                    Context.Site.SetDisplayMode(DisplayMode.Preview, DisplayModeDuration.Remember);
                    Assert.True(Context.PageMode.IsPreview);
                }

                var result = _mhpRepository.GetArticles(0, "", dbConstructionProgressId.ToString());

                Assert.NotNull(result);
                Assert.Equal(2, result.Count());
            }
        }

        public static IEnumerable<object[]> GetFilterTypes()
        {
            var dbFilterByPhase = GetFilterBy("0");
            var dbFilterByMonth = GetFilterBy("2");

            var dbFilterByQuarter = GetFilterBy("3");

            var dbFilterByYear = GetFilterBy("1");

            var data = new List<object[]>
            {
                new object[] { dbFilterByPhase },
                new object[] { dbFilterByMonth },
                new object[] { dbFilterByQuarter },
                new object[] { dbFilterByYear }
            };

            return data;
        }

        public static IEnumerable<object[]> GetArticles()
        {
            var dbQ1Article = new DbItem("Article1", ID.NewID,
                Foundation.BaseTemplates.Templates.MyHomePlusPages.MyHomePlusConstructionProgressArticlePage)
            {
                new DbField("Article Date", Templates.ConstructionProgressArticle.Fields.ArticleDate)
                {
                    Value = "20210409T131600Z"
                }
            };

            var dbQ2Article = new DbItem("Article1", ID.NewID,
                Foundation.BaseTemplates.Templates.MyHomePlusPages.MyHomePlusConstructionProgressArticlePage)
            {
                new DbField("Article Date", Templates.ConstructionProgressArticle.Fields.ArticleDate)
                {
                    Value = "20210709T131600Z"
                }
            };

            var dbQ3Article = new DbItem("Article1", ID.NewID,
                Foundation.BaseTemplates.Templates.MyHomePlusPages.MyHomePlusConstructionProgressArticlePage)
            {
                new DbField("Article Date", Templates.ConstructionProgressArticle.Fields.ArticleDate)
                {
                    Value = "20211009T131600Z"
                }
            };

            var dbQ4Article = new DbItem("Article1", ID.NewID,
                Foundation.BaseTemplates.Templates.MyHomePlusPages.MyHomePlusConstructionProgressArticlePage)
            {
                new DbField("Article Date", Templates.ConstructionProgressArticle.Fields.ArticleDate)
                {
                    Value = "20210109T131600Z"
                }
            };

            var data = new List<object[]>
            {
                new object[] { dbQ1Article },
                new object[] { dbQ2Article },
                new object[] { dbQ3Article },
                new object[] { dbQ4Article }
            };

            return data;
        }

        public static IEnumerable<object[]> GetItems()
        {
            var dbFilterByPhase = GetFilterBy("0");
            var dbFilterByMonth = GetFilterBy("2");
            var dbFilterByQuarter = GetFilterBy("3");
            var dbFilterByYear = GetFilterBy("1");

            var data = new List<object[]>
            {
                new object[] { dbFilterByPhase, 0, dbFilterByPhase.ID.ToString() },
                new object[] { dbFilterByMonth, 2, "April-2021" },
                new object[] { dbFilterByQuarter, 3, "2-2021" },
                new object[] { dbFilterByQuarter, 3, "0-sdfsf"},
                new object[] { dbFilterByYear, 1, "2021" }
            };

            return data;
        }

        private static DbItem GetFilterBy(string value)
        {
            return new DbItem("FilterBy", ID.NewID)
            {
                new DbField("Value", Foundation.BaseTemplates.Templates.SettingItemMultipleValues.Fields.SettingValue)
                {
                    Value = value
                }
            };
        }
        #endregion

        #region Development
        [Fact]
        public void GetDevelopmentTheme_Default_ReturnsTheme()
        {
            const string primaryColor = "red";
            var dbDevItem = new DbItem("Development", ID.NewID,
                Foundation.BaseTemplates.Templates.MyHomePlusPages.MyHomePlusDevelopmentPage)
            {
                new DbField("primary", Foundation.BaseTemplates.Templates.BaseTheme.Fields.Primary)
                {
                    Value = primaryColor
                },
                new DbField("secondary", Foundation.BaseTemplates.Templates.BaseTheme.Fields.Secondary)
                {
                    Value = "green"
                },
                new DbField("tertiary", Foundation.BaseTemplates.Templates.BaseTheme.Fields.Tertiary)
                {
                    Value = "blue"
                }
            };
            _db.Add(dbDevItem);
            var item = _db.GetItem(dbDevItem.ID);

            var result = _mhpRepository.GetDevelopmentTheme(item);
            Assert.NotNull(result);
            Assert.Equal(result.PrimaryColor, primaryColor);
        }

        [Fact]
        public void GetLogo_Default_ReturnsLogo()
        {
            var imageFieldId = ID.NewID;
            const string imageFieldValue = "imageValue";
            var dbDevItem = new DbItem("Development", ID.NewID,
                Foundation.BaseTemplates.Templates.MyHomePlusPages.MyHomePlusDevelopmentPage)
            {
                new DbField("imageFieldId",imageFieldId )
                {
                    Value = imageFieldValue
                }
            };
            _db.Add(dbDevItem);
            var item = _db.GetItem(dbDevItem.ID);

            var result = _mhpRepository.GetLogo(item, imageFieldId);
            Assert.NotNull(result);
            Assert.Equal(result.Image, imageFieldValue);
        }

        [Fact]
        public void PopulateDevelopmentItemStep1_Default_ReturnsModel()
        {
            _substituteDictionaryExtensions.Dictionary("/ViewDevelopment", "View development")
                .ReturnsForAnyArgs("ViewDevelopment");
            _substituteDictionaryExtensions.Dictionary("/MeetTheTeam", "Meet the team")
                .ReturnsForAnyArgs("MeetTheTeam");
            _substituteDictionaryExtensions.Dictionary("/ConstructionProgress", "Construction progress")
                .ReturnsForAnyArgs("ConstructionProgress");
            _substituteDictionaryExtensions.Dictionary("/AboutMyDevelopment", "About my development")
                .ReturnsForAnyArgs("AboutMyDevelopment");

            var dbBrandItem = new DbItem("brand", Templates.DevelopmentBrand.Fields.Link);
            _db.Add(dbBrandItem);
            var dbSubPage = new DbItem("subPage", ID.NewID);
            _db.Add(dbSubPage);
            var subPageItem = _db.GetItem(dbSubPage.ID);

            var dbDevItem = new DbItem("Development", ID.NewID,
                Foundation.BaseTemplates.Templates.MyHomePlusPages.MyHomePlusDevelopmentPage)
            {
                new DbField("brand",Templates.Pages.MyHomePlusDevelopmentPage.Fields.Brand )
                {
                    Value = dbBrandItem.ID.ToString()
                },
                new DbField("brandImage",Templates.DevelopmentBrand.Fields.Logo)
                {
                    Value = "imageValue"
                },
                new DbField("pageTitle",Templates.Pages.MyHomePlusDevelopmentPage.Fields.PageTitle)
                {
                    Value = "page title"
                },
                new DbField("address",Templates.Pages.MyHomePlusDevelopmentPage.Fields.Address)
                {
                    Value = "address"
                },
                new DbField("shortDescription",Foundation.BaseTemplates.Templates.Base.ShortDescription)
                {
                    Value = "short Description"
                },
                new DbField("MeetTheTeam",Templates.Pages.MyHomePlusDevelopmentPage.Fields.MeetTheTeam)
                {
                    Value = subPageItem.Url()
                },
                new DbField("ConstructionProgress",Templates.Pages.MyHomePlusDevelopmentPage.Fields.ConstructionProgress)
                {
                    Value = subPageItem.Url()
                },
                new DbField("AboutMyDevelopment",Templates.Pages.MyHomePlusDevelopmentPage.Fields.AboutMyDevelopment)
                {
                    Value = subPageItem.Url()
                }
            };
            _db.Add(dbDevItem);
            var item = _db.GetItem(dbDevItem.ID);

            var result = _mhpRepository.PopulateDevelopmentItem(item);

            Assert.NotNull(result);
        }
        #endregion

        #region FilingCabinet

        [Fact]
        public void GetComponentTitle_Default_ReturnsValue()
        {
            // arrange
            var dbDatsource = new DbItem("datsourceItem", ID.NewID)
            {
                new DbField("title",Templates.FilingCabinet.Fields.Title)
                {
                    Value = "some title here"
                }
            };
            _db.Add(dbDatsource);

            var dsItem = _db.GetItem(dbDatsource.ID);

            using (RenderingContext.EnterContext(new Rendering() { Item = dsItem }))
            {
                // act
                var result = _mhpRepository.GetComponentTitle();
                // assert
                Assert.NotEmpty(result);
            }
        }

        [Fact]
        public void GetAllTabItems_Default_ReturnsNotNull()
        {
            // arrange
            var dbTab1 = new DbItem("tab1", ID.NewID);
            var dbTab2 = new DbItem("tab2", ID.NewID);
            var dbDatsource = new DbItem("datsourceItem", ID.NewID)
            {
                new DbField("MultilistField",Templates.FilingCabinet.Fields.SourceItems)
                {
                    Type = "MultilistField",
                    Value = dbTab1.ID + "|" + dbTab2.ID
                }
            };
            _db.Add(dbTab1);
            _db.Add(dbTab2);
            _db.Add(dbDatsource);

            var dsItem = _db.GetItem(dbDatsource.ID);

            using (RenderingContext.EnterContext(new Rendering() { Item = dsItem }))
            {
                // act
                var result = _mhpRepository.GetAllTabItems();
                // assert
                Assert.NotEmpty(result);
            }
        }

        [Fact]
        public void GetIconPath_Default_ReturnsNull()
        {
            // arrange
            var dbFilingCabinetIcons = new DbItem("Icons", ID.NewID)
            {
                new DbItem("docx", ID.NewID)
                {
                    new DbField("icon", Templates.FilingCabinetIcons.Fields.Icon)
                    {
                        Value = new DbItem("my-image", ID.NewID).FullPath
                    }
                },
                new DbItem("empty", ID.NewID)
                {
                    new DbField("icon2", ID.NewID)
                    {
                        Value = "https://domain/empty.png"
                    }
                }
            };
            _db.Add(dbFilingCabinetIcons);
            var icons = _db.GetItem(dbFilingCabinetIcons.ID);

            var adminPlusDocument = MhpHelper.ReservedAdminPlusFilingCabinet().Documents.FirstOrDefault();

            // act
            _mhpRepository.GetIconPath(adminPlusDocument);

            // assert
            Assert.Null(adminPlusDocument.Type);
        }

        [Fact]
        public void GetFilingCabinetItems_Default_ReturnsNotNull()
        {
            //arrange
            var dbFilingCabinetItems = new DbItem("FilingCabinetItems", ID.NewID)
            {
                new DbItem("reserved", ID.NewID)
                {
                    new DbField("type", Templates.FilingCabinetItems.Fields.CategoryType)
                    {
                        Value = "reserved"
                    }
                },
                new DbItem("exchanged", ID.NewID)
            };
            _db.Add(dbFilingCabinetItems);
            var items = _db.GetItem(dbFilingCabinetItems.ID);

            var mockedData = MhpHelper.MockedAdminPlusProperty("reserved");
            _substituteAdminPlusPropertyService.GetAdminPlusProperty("investor1@gmail.com", "A430", "P0002", "reserved").ReturnsForAnyArgs(mockedData);

            //act
            var result = _mhpRepository.GetFilingCabinetItems("D001", "P0001", "reserved");

            //assert
            Assert.NotNull(result);
        }

        #endregion

        #region Guide

        [Fact]
        public void GetGuide_Default_ReturnsValue()
        {
            var dataSourceItemId = ID.NewID;

            _db.Add(new DbItem("BuyingGuideDataSourceItem", dataSourceItemId, Templates.Guide.ID)
            {
                {Templates.Guide.Fields.Title, "Buying Guide"},
                {Templates.Guide.Fields.Image, "/~media/buyingGuide/HeaderImage.jpg"},
                {Templates.Guide.Fields.SubSectionsHeadingLabel, "Details About"},
                {Templates.Guide.Fields.DownloadSectionHeadingLabel, "Download my buying guide"}
            });

            var dataSourceItem = _db.GetItem(dataSourceItemId);

            using (RenderingContext.EnterContext(new Rendering() { Item = dataSourceItem, DataSource = dataSourceItemId.ToString() }))
            {
                var result = _mhpRepository.GetGuide();

                Assert.NotNull(result);
            }
        }

        [Fact]
        public void GetGuide_DataSourceId_IsNull()
        {
            var result = _mhpRepository.GetGuide();

            Assert.Null(result);
        }

        [Fact]
        public void GetGuide_DataSource_IsNull()
        {
            var dataSourceItemId = ID.NewID;

            using (RenderingContext.EnterContext(new Rendering() { DataSource = dataSourceItemId.ToString() }))
            {
                var result = _mhpRepository.GetGuide();

                Assert.Null(result);
            }
        }

        #endregion

        #region UserInfo
        [Fact]
        public void GetUserEmail_Default_ReturnsNotNull()
        {
            var model = new ContactInformation()
            {
                Email = "a@a.com"
            };
            //arrange
            _substituteSessionManagerService.GetSessionValue<ContactInformation>(Foundation.ExternalWebAPI.Constants.DynamicsOData
                .GeneralSetting.UserProfileSessionKey).ReturnsForAnyArgs(model);

            //act
            var result = _mhpRepository.GetUserEmail();

            //assert
            Assert.NotEmpty(result);
        }
        #endregion

        #region RTE replacements
        [Fact]
        public void GetFinalHtmlText_Default_ReturnsValue()
        {
            // arrange
            const string replacementText = "Today's test";
            const string textToBeReplaced = "<h1>{{token}}</h1>";
            var dictionary = new Dictionary<string, string>();
            dictionary.Add("{{token}}", replacementText);

            // act
            var result = _mhpRepository.GetFinalHtmlText(textToBeReplaced, dictionary);
            // assert
            Assert.NotEmpty(result);
        }

        [Fact]
        public void GetFinalHtmlText_NoTextToBeReplaced_ReturnsEmpty()
        {
            // arrange
            var dictionary = new Dictionary<string, string>();

            // act
            var result = _mhpRepository.GetFinalHtmlText(string.Empty, dictionary);
            // assert
            Assert.Empty(result);
        }

        [Fact]
        public void GetContactTeamUrl_Default_ReturnsValue()
        {
            // arrange
            var dbMeetTheTeam = new DbItem("meetTheTeam", ID.NewID);
            _db.Add(dbMeetTheTeam);
            var dbItem = new DbItem("development", ID.NewID)
            {
                new DbLinkField("meetTheTeam", Templates.Pages.MyHomePlusDevelopmentPage.Fields.MeetTheTeam)
                {
                    TargetID = dbMeetTheTeam.ID,
                    Text = "test",
                    Title = "test"
                }
        };
            _db.Add(dbItem);
            var devItem = _db.GetItem(dbItem.ID);

            // act
            var result = _mhpRepository.GetContactTeamUrl(devItem);
            // assert
            Assert.NotEmpty(result);
        }

        #endregion

        [Fact]
        public void GetMhpDynamicPage_Default_ReturnsValue()
        {
            _db.Configuration.Settings["BuyingGuideItemPath"] = "/sitecore/content/buyingGuide";
            var dbBuyingGuideItem = new DbItem("buyingGuide", ID.NewID,
                Foundation.BaseTemplates.Templates.MyHomePlusPages.MyHomePlusPropertyDetailsPage);
            _db.Add(dbBuyingGuideItem);

            var siteContext = GetSiteContext();

            using (new SiteContextSwitcher(siteContext))
            {
                var result = _mhpRepository.GetMhpDynamicPage("BuyingGuideItemPath");

                Assert.NotNull(result);
            }
        }

        [Fact]
        public void GetMhpDynamicPage_EmptyPath_ReturnsNull()
        {
            _db.Configuration.Settings["BuyingGuideItemPath"] = "/sitecore/content/buyingGuide";

            var siteContext = GetSiteContext();

            using (new SiteContextSwitcher(siteContext))
            {
                var result = _mhpRepository.GetMhpDynamicPage("BuyingGuideItemPath");

                Assert.Null(result);
            }
        }

        private static FakeSiteContext GetSiteContext(string extraRootPath = "")
        {
            // Arrange
            return new FakeSiteContext(new StringDictionary()
            {
                ["database"] = "master",
                ["rootPath"] = "/sitecore/content" + extraRootPath,
                ["startItem"] = "/Home",
                ["scheme"] = "https",
                ["name"] = "websiteName",
                ["culture"] = "en"
            });
        }
    }
}
