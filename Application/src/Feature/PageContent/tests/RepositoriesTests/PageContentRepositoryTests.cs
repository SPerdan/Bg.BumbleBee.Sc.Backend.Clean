using BG.Feature.PageContent.Models;
using BG.Feature.PageContent.Repositories;
using BG.Feature.PageContent.Tests.Helpers;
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

namespace BG.Feature.PageContent.Tests.RepositoriesTests
{
    public class PageContentRepositoryTests : IDisposable
    {
        private readonly Db _db;

        private readonly IPageContentRepository _pageContentRepository;

        // Will run before each test
        public PageContentRepositoryTests()
        {
            _db = new Db();
            _db.Configuration.Settings[Constants.GenericNews.Filters.CategoryPath] = "/sitecore/content/Microsite1/Home/SiteSettings/PageContent/GenericNews/Categories";

            var substituteDictionaryExtensions = Substitute.For<IDictionaryExtensions>();
            _pageContentRepository = new PageContentRepository(substituteDictionaryExtensions);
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

        [Fact]
        public void GetImageField_Default_ReturnsItem()
        {
            // Arrange
            var dbItem = new DbItem("Item", ID.NewID);
            var dbImageField = new DbField(Templates.Statistics.Fields.Image)
            {
                Value = dbItem.ID.ToString(),
                Type = "ImageField"
            };

            var dbDataSourceItem = new DbItem("Media Item", ID.NewID)
            {
                dbImageField
            };

            _db.Add(dbItem);
            _db.Add(dbDataSourceItem);

            var dataSourceItem = _db.GetItem(dbDataSourceItem.ID);

            //Inject expected item in Context
            using (RenderingContext.EnterContext(new Rendering() { Item = dataSourceItem }))
            {
                // Act
                var result = _pageContentRepository.GetImageField(Templates.Statistics.Fields.Image);

                // Assert
                Assert.NotNull(result);
            }
        }

        [Fact]
        public void GetImageField_Default_ReturnsNull()
        {
            // Act
            // No Rendering initialized, exception occurs in tested method
            var result = _pageContentRepository.GetImageField(ID.NewID);

            Assert.Null(result);
        }


        [Fact]
        public void GetGenericNewsArticleItems_Default_ReturnsItems()
        {
            // Arrange
            var siteContext = SetFakeContext("/sitecore/content/Microsite1");

            SetDbStructure(_db);

            // Create items
            var genericNewsArticleDbItem1 = CreateNewsArticleItem("Article 1", "2020", DateTime.Now.ToString());
            InsertItemAtPath(_db, "/sitecore/content/Microsite1/Home/Generic News Page", genericNewsArticleDbItem1);

            var genericNewsArticleDbItem2 = CreateNewsArticleItem("Article 2", "2021", DateTime.Now.ToString());
            InsertItemAtPath(_db, "/sitecore/content/Microsite1/Home/Generic News Page", genericNewsArticleDbItem2);

            var genericNewsArticleDbItem3 = CreateNewsArticleItem("Article 3", string.Empty, DateTime.Now.ToString());
            InsertItemAtPath(_db, "/sitecore/content/Microsite1/Home/Generic News Page", genericNewsArticleDbItem3);

            using (new SiteContextSwitcher(siteContext))
            {
                // Act
                var result = _pageContentRepository.GetGenericNewsArticleItems();

                // Assert
                Assert.NotNull(result);
                Assert.Equal(2, result.Count());
            }
        }

        [Fact]
        public void GetGenericNewsArticleItemsDate_Default_ReturnsItems()
        {
            // Arrange
            const string categoriesPath = "/sitecore/content/Microsite1/Home/SiteSettings/PageContent/GenericNews/Categories"; 
            const string genericNewsPagesPath = "/sitecore/content/Microsite1/Home/Generic News Page";

            var siteContext = SetFakeContext(string.Empty);

            SetDbStructure(_db);

            // Create items
            var categoryDbItem1 = CreateCategoryItem("2020", "2020");
            InsertItemAtPath(_db, categoriesPath, categoryDbItem1);

            var categoryItem1 = _db.Database.GetItem(categoriesPath + "/2020");

            var genericNewsArticleDbItem1 = CreateNewsArticleItem("Article 1", categoryItem1.ID.ToString(), DateTime.Now.ToString());
            InsertItemAtPath(_db, genericNewsPagesPath, genericNewsArticleDbItem1);

            var categoryDbItem2 = CreateCategoryItem("2021", "2021");
            InsertItemAtPath(_db, categoriesPath, categoryDbItem2);

            var categoryItem2 = _db.Database.GetItem(categoriesPath + "/2021");

            var genericNewsArticleDbItem2 = CreateNewsArticleItem("Article 2", categoryItem2.ID.ToString(), DateTime.Now.ToString());
            InsertItemAtPath(_db, genericNewsPagesPath, genericNewsArticleDbItem2);

            var genericNewsArticleDbItem3 = CreateNewsArticleItem("Article 3", string.Empty, DateTime.Now.ToString());
            InsertItemAtPath(_db, genericNewsPagesPath, genericNewsArticleDbItem3);

            var genericNewsArticleItem1 = _db.Database.GetItem(genericNewsPagesPath +"/Article 1");
            var genericNewsArticleItem2 = _db.Database.GetItem(genericNewsPagesPath + "/Article 2");
            var genericNewsArticleItem3 = _db.Database.GetItem(genericNewsPagesPath + "/Article 3");

            using (new SiteContextSwitcher(siteContext))
            {
                // Act
                var result = _pageContentRepository
                    .GetGenericNewsArticleItemsDate(
                        new List<Item>
                        {
                            genericNewsArticleItem1,
                            genericNewsArticleItem2,
                            genericNewsArticleItem3
                        }, "2020");

                // Assert
                Assert.NotNull(result);
                Assert.Single(result);
            }
        }

        [Fact]
        public void GetGenericNewsTags_Default_ReturnsItems()
        {
            const string categoriesPath = "/sitecore/content/Microsite1/Home/SiteSettings/PageContent/GenericNews/Categories";
            const string genericNewsPagesPath = "/sitecore/content/Microsite1/Home/Generic News Page";

            var siteContext = SetFakeContext(string.Empty);

            SetDbStructure(_db);

            // Create items
            var categoryDbItem1 = CreateCategoryItem("2020", "2020");
            InsertItemAtPath(_db, categoriesPath, categoryDbItem1);

            var categoryItem1 = _db.Database.GetItem(categoriesPath + "/2020");

            var genericNewsArticleDbItem1 = CreateNewsArticleItem("Article 1", categoryItem1.ID.ToString(), DateTime.Now.ToString());
            InsertItemAtPath(_db, genericNewsPagesPath, genericNewsArticleDbItem1);

            var categoryDbItem2 = CreateCategoryItem("2021", "2021");
            InsertItemAtPath(_db, categoriesPath, categoryDbItem2);

            var categoryItem2 = _db.Database.GetItem(categoriesPath + "/2021");

            var genericNewsArticleDbItem2 = CreateNewsArticleItem("Article 2", categoryItem2.ID.ToString(), DateTime.Now.ToString());
            InsertItemAtPath(_db, genericNewsPagesPath, genericNewsArticleDbItem2);

            var genericNewsArticleDbItem3 = CreateNewsArticleItem("Article 3", string.Empty, DateTime.Now.ToString());
            InsertItemAtPath(_db, genericNewsPagesPath, genericNewsArticleDbItem3);

            var genericNewsArticleItem1 = _db.Database.GetItem(genericNewsPagesPath + "/Article 1");
            var genericNewsArticleItem2 = _db.Database.GetItem(genericNewsPagesPath + "/Article 2");
            var genericNewsArticleItem3 = _db.Database.GetItem(genericNewsPagesPath + "/Article 3");

            using (new SiteContextSwitcher(siteContext))
            {
                // Act
                var result = _pageContentRepository
                    .GetGenericNewsTags(
                        new List<Item>
                        {
                            genericNewsArticleItem1,
                            genericNewsArticleItem2,
                            genericNewsArticleItem3
                        });

                // Assert
                Assert.NotNull(result);
                Assert.Equal(3,result.Count());
            }
        }

        [Fact]
        public void GetTravelTimelineCards_Default_ReturnsListItems()
        {
            // Arrange
            var DummyDataTravelTimelineCardItems = PageContentHelper.BuildDummyTravelTimelineCardStruct(_db).Children;
            var DummyItems = new List<Item>();

            foreach (var item in DummyDataTravelTimelineCardItems)
            {
                DummyItems.Add(_db.GetItem(item.ID));
            }

            var Expected = PageContentHelper.PopulateTravelTimelineCards();

            var SubstituteDictionaryExtensions = Substitute.For<IDictionaryExtensions>();
            var SubstitutePageContentRepository = Substitute.ForPartsOf<PageContentRepository>(SubstituteDictionaryExtensions);
            SubstitutePageContentRepository
                .WhenForAnyArgs(x => x.GetTravelTimelineCardSubItems(default))
                .DoNotCallBase();
            SubstitutePageContentRepository
                .WhenForAnyArgs(x => x.GetImageData(default, default))
                .DoNotCallBase();

            var ReturnSubItems = PageContentHelper.PopulateTravelTimelineSubCardElements(1);
            SubstitutePageContentRepository
                .GetTravelTimelineCardSubItems(default)
                .ReturnsForAnyArgs(ReturnSubItems);
            SubstitutePageContentRepository
                .GetImageData(default, default)
                .ReturnsForAnyArgs(PageContentHelper.GetDummyImageData());

            // Act
            var Result = SubstitutePageContentRepository.GetTravelTimelineCards(DummyItems);

            // Assert
            Assert.Equal(Expected.Count(), Result.Count());
            Assert.Equal(
                Expected.FirstOrDefault().ListTravelMethodsTimes.Count(),
                Result.FirstOrDefault().ListTravelMethodsTimes.Count()
            );
            Assert.Equal(Expected.FirstOrDefault().Distance, Result.FirstOrDefault().Distance);
            Assert.Equal(Expected.FirstOrDefault().LandmarkTitle, Result.FirstOrDefault().LandmarkTitle);
            Assert.Equal(Expected.FirstOrDefault().Measure, Result.FirstOrDefault().Measure);
        }

        [Fact]
        public void GetTravelTimelineCards_Error_NoSubItems()
        {
            // Arrange
            var DummyDataTravelTimelineCardItems = PageContentHelper.BuildDummyTravelTimelineCardStruct(_db).Children;
            var DummyItems = new List<Item>();

            foreach (var item in DummyDataTravelTimelineCardItems)
            {
                DummyItems.Add(_db.GetItem(item.ID));
            }

            var Expected = PageContentHelper.PopulateTravelTimelineCards(false);

            var SubstituteDictionaryExtensions = Substitute.For<IDictionaryExtensions>();
            var SubstitutePageContentRepository = Substitute.ForPartsOf<PageContentRepository>(SubstituteDictionaryExtensions);
            SubstitutePageContentRepository
                .WhenForAnyArgs(x => x.GetTravelTimelineCardSubItems(default))
                .DoNotCallBase();

            SubstitutePageContentRepository
                .GetTravelTimelineCardSubItems(default)
                .ReturnsForAnyArgs(new List<TravelTypeTimePeriod>());

            // Act
            var Result = SubstitutePageContentRepository.GetTravelTimelineCards(DummyItems);

            // Assert
            Assert.Equal(Expected.Count(), Result.Count());
            Assert.Equal(
                Expected.FirstOrDefault().ListTravelMethodsTimes.Count(),
                Result.FirstOrDefault().ListTravelMethodsTimes.Count()
            );

        }

        [Fact]
        public void GetTravelTimelineCards_Error_NoCardItems()
        {
            // Arrange
            var DummyItems = new List<Item>();

            var Expected = new List<TravelTimelineCard>();

            // Act
            var Result = _pageContentRepository.GetTravelTimelineCards(DummyItems);

            // Assert
            Assert.Equal(Expected.Count, Result.Count());
        }

        [Fact]
        public void GetTravelTimelineCards_Error_ExceptionThrown()
        {
            // Arrange
            var DummyDataTravelTimelineCardItems = PageContentHelper.BuildDummyTravelTimelineCardStruct(_db).Children;
            var DummyItems = new List<Item>();

            foreach (var item in DummyDataTravelTimelineCardItems)
            {
                DummyItems.Add(_db.GetItem(item.ID));
            }

            var Expected = new List<TravelTimelineCard>();

            var SubstituteDictionaryExtensions = Substitute.For<IDictionaryExtensions>();
            var SubstitutePageContentRepository = Substitute.ForPartsOf<PageContentRepository>(SubstituteDictionaryExtensions);
            SubstitutePageContentRepository
                .WhenForAnyArgs(x => x.GetTravelTimelineCardSubItems(default))
                .DoNotCallBase();
            SubstitutePageContentRepository
                .WhenForAnyArgs(x => x.GetTravelTimelineCardSubItems(default))
                .Do(call => throw new Exception("Dummy Exception Thrown"));

            // Act
            var Result = SubstitutePageContentRepository.GetTravelTimelineCards(DummyItems);

            // Assert
            Assert.Equal(Expected.Count, Result.Count());
        }

        /// <summary>
        /// Build timeline card struct with no measure.
        /// Assert true if return measure is mile with distance = 1;
        /// </summary>
        [Fact]
        public void GetTravelTimelineCards_Error_InvalidMeasure1()
        {
            var result = SetUp_TravelTimelineCards_Error_InvalidMeasure(1);
            // Assert
            Assert.NotNull(result);
            Assert.Equal("mile", result.First().Measure);
        }

        /// <summary>
        /// Build timeline card struct with no measure.
        /// Assert true if return measure is miles with distance <> 1;
        /// </summary>
        [Fact]
        public void GetTravelTimelineCards_Error_InvalidMeasure2()
        {
            var result = SetUp_TravelTimelineCards_Error_InvalidMeasure(2);
            // Assert
            Assert.NotNull(result);
            Assert.Equal("miles", result.First().Measure);
        }

        [Fact]
        public void GetTravelTimelineCardSubItems_Default_ReturnsListItems()
        {
            // Arrange
            var DummyDataCardTypeTime = PageContentHelper.BuildDummyCardTypeTimeData(_db).Select(x => x.ID);
            var DummyItems = new List<Item>();

            foreach (var item in DummyDataCardTypeTime)
            {
                DummyItems.Add(_db.GetItem(item));
            }

            var Expected = PageContentHelper.PopulateTravelTimelineSubCardElements(3);

            var SubstituteDictionaryExtensions = Substitute.For<IDictionaryExtensions>();
            var SubstitutePageContentRepository = Substitute.ForPartsOf<PageContentRepository>(SubstituteDictionaryExtensions);
            SubstitutePageContentRepository
                .WhenForAnyArgs(x => x.GetImageData(default, default))
                .DoNotCallBase();
            SubstitutePageContentRepository
                .GetImageData(default, default)
                .ReturnsForAnyArgs(PageContentHelper.GetDummyImageData());

            // Act
            var Result = SubstitutePageContentRepository.GetTravelTimelineCardSubItems(DummyItems);

            // Assert
            Assert.Equal(Expected.Count(), Result.Count());
            Assert.Equal(Expected.FirstOrDefault().IconAlt, Result.FirstOrDefault().IconAlt);
            Assert.Equal(Expected.FirstOrDefault().Period, Result.FirstOrDefault().Period);
            Assert.Equal(Expected.FirstOrDefault().Time, Result.FirstOrDefault().Time);

        }

        [Fact]
        public void GetTravelTimelineCardSubItems_Error_NoCardItems()
        {
            // Arrange
            var DummyItems = new List<Item>();
            var Expected = new List<TravelTypeTimePeriod>();

            // Act
            var Result = _pageContentRepository.GetTravelTimelineCardSubItems(DummyItems);

            // Assert
            Assert.Equal(Expected.Count, Result.Count());
        }

        [Fact]
        public void GetTravelTimelineCardSubItems_Error_ExceptionThrown()
        {
            // Arrange
            var DummyDataCardTypeTime = PageContentHelper.BuildDummyCardTypeTimeData(_db).Select(x => x.ID);
            var DummyItems = new List<Item>();

            foreach (var item in DummyDataCardTypeTime)
            {
                DummyItems.Add(_db.GetItem(item));
            }

            var Expected = new List<TravelTypeTimePeriod>();

            var SubstituteDictionaryExtensions = Substitute.For<IDictionaryExtensions>();
            var SubstitutePageContentRepository = Substitute.ForPartsOf<PageContentRepository>(SubstituteDictionaryExtensions);
            SubstitutePageContentRepository
                .WhenForAnyArgs(x => x.GetImageData(default, default))
                .DoNotCallBase();
            SubstitutePageContentRepository
                .WhenForAnyArgs(x => x.GetImageData(default, default))
                .Do(call => throw new Exception("Dummy Exception Thrown"));

            // Act
            var Result = SubstitutePageContentRepository.GetTravelTimelineCardSubItems(DummyItems);

            // Assert
            Assert.Equal(Expected.Count, Result.Count());
        }

        private static void SetDbStructure(Db db)
        {
            var dbStructure =
                    new DbItem("Microsite1", new ID())
                    {
                        new DbItem("Home", new ID())
                        {
                            new DbItem("Generic News Page", new ID(), Templates.GenericNews.GenericNewsPage.ID),
                            new DbItem("SiteSettings", new ID())
                            {
                                new DbItem("PageContent", new ID())
                                {
                                    new DbItem("GenericNews", new ID())
                                    {
                                        new DbItem("Categories", new ID())
                                    }
                                }
                            }
                        }
                    };

            db.Add(dbStructure);
        }

        private static DbItem CreateNewsArticleItem(string name, string typeOfCategory, string date)
        {
            return new DbItem(name, new ID(), Templates.GenericNews.GenericNewsArticle.ID)
            {
                new DbField("Date", Templates.GenericNews.GenericNewsArticle.Fields.Date)
                {
                    Value = date
                },
                new DbField("Type Of Category", Templates.GenericNews.GenericNewsArticle.Fields.TypeOfCategory)
                {
                    Value = typeOfCategory
                }
            };
        }

        private static DbItem CreateCategoryItem(string name, string value)
        {
            return new DbItem(name, new ID())
            {
                new DbField("Value", Templates.GenericNews.Categories.Fields.Value)
                {
                    Value = value
                }
            };
        }

        private static void InsertItemAtPath(Db db, string path, DbItem item)
        {
            var parentItem = db.Database.GetItem(path);
            item.ParentID = parentItem.ID;
            db.Add(item);
        }

        private static FakeSiteContext SetFakeContext(string rootPath)
        {
            // Arrange
            return new FakeSiteContext(new StringDictionary
            {
                ["rootPath"] = rootPath,
                ["database"] = "master",
                ["name"] = "website",
                ["domain"] = "extranet",
                ["startItem"] = "/Home"
            });
        }

        /// <summary>
        /// Set up for invalid distance test.
        /// </summary>
        /// <param name="distance"></param>
        /// <returns></returns>
        private IEnumerable<TravelTimelineCard> SetUp_TravelTimelineCards_Error_InvalidMeasure(int distance)
        {
            // Arrange
            var DummyDataTravelTimelineCardItems = PageContentHelper.BuildDummyTravelTimelineCardStruct(_db, distance).Children;
            var DummyItems = new List<Item>();

            foreach (var item in DummyDataTravelTimelineCardItems)
            {
                DummyItems.Add(_db.GetItem(item.ID));
            }

            var SubstituteDictionaryExtensions = Substitute.For<IDictionaryExtensions>();
            var SubstitutePageContentRepository = Substitute.ForPartsOf<PageContentRepository>(SubstituteDictionaryExtensions);
            SubstitutePageContentRepository
                .WhenForAnyArgs(x => x.GetTravelTimelineCardSubItems(default))
                .DoNotCallBase();

            // Act
            return SubstitutePageContentRepository.GetTravelTimelineCards(DummyItems);
        }
    }
}
