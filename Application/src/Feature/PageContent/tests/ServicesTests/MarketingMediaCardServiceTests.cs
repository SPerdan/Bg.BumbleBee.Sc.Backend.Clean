using BG.Feature.PageContent.Services;
using BG.Foundation.Dictionary.Helpers;
using NSubstitute;
using Sitecore;
using Sitecore.Collections;
using Sitecore.Data;
using Sitecore.FakeDb;
using Sitecore.FakeDb.Sites;
using Sitecore.Mvc.Presentation;
using Sitecore.Sites;
using System;
using Xunit;

namespace BG.Feature.PageContent.Tests.ServicesTests
{
    public class MarketingMediaCardServiceTests : IDisposable
    {
        private readonly Db _db;

        private readonly IDictionaryExtensions _substituteDictionary;
        private readonly MarketingMediaCardService marketingMediaCardService;
        private readonly string emptyComponentMessage = "Empty Component Message";

        // Will run before each test
        public MarketingMediaCardServiceTests()
        {
            _db = new Db();
            _substituteDictionary = Substitute.For<IDictionaryExtensions>();
            marketingMediaCardService = new MarketingMediaCardService(_substituteDictionary);
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            // clean up code
            if (!disposing || _db == null)
            {
                return;
            }
            _db.Dispose();
        }

        [Fact]
        public void GetMarketingMediaItemsData_NoSource_ReturnsEmptyMessage()
        {
            // Arrange
            var dbItem = new DbItem("page", ID.NewID);
            var dbDatsource = new DbItem("datsourceItem", ID.NewID);
            _db.Add(dbItem);
            _db.Add(dbDatsource);

            _substituteDictionary.Dictionary("/EmptyComponent", "EmptyComponent").ReturnsForAnyArgs(emptyComponentMessage);

            // Act
            Context.Item = null;

            var result = marketingMediaCardService.GetMarketingMediaCardsData();

            // Assert
            Assert.Equal(emptyComponentMessage, result.EmptyComponentMessage);
            Assert.Null(result.MarketingMediaItem);
            Assert.Null(result.MarketingMediaItems);
        }

        [Fact]
        public void GetMarketingMediaItemsData_Default_ReturnsItem()
        {
            // Arrange
            var dbItem = new DbItem("page", ID.NewID);
            var dbDatsource = new DbItem("datsourceItem", ID.NewID)
            {
                new DbField("Link", Templates.MarketingMediaCard.Fields.Link)
                {
                    Value = "A HREF Link"
                }
            };
            _db.Add(dbItem);
            _db.Add(dbDatsource);

            var dsItem = _db.GetItem(dbDatsource.ID);
            Context.Item = _db.GetItem(dbItem.ID);

            var testSite = SetFakeSitecoreContext();

            using (new SiteContextSwitcher(testSite))
            {
                using (RenderingContext.EnterContext(new Rendering() { Item = dsItem, DataSource = dsItem.ID.ToString() }))
                {
                    // Act
                    var result = marketingMediaCardService.GetMarketingMediaCardsData();

                    // Assert
                    Assert.False(Context.PageMode.IsExperienceEditor);
                    Assert.NotNull(result.MarketingMediaItem);
                    Assert.Equal(dsItem.ID.ToString(), RenderingContext.CurrentOrNull.Rendering.DataSource);
                    Assert.Null(result.MarketingMediaItems);
                    Assert.Null(result.EmptyComponentMessage);
                }
            }
        }

        [Fact]
        public void GetMarketingMediaItemsData_ExperienceEditorMode_Default_ReturnsItem()
        {
            // Arrange
            var dbItem = new DbItem("page", ID.NewID);
            var dbDatsource = new DbItem("datsourceItem", ID.NewID)
            {
                new DbField("Link", Templates.MarketingMediaCard.Fields.Link)
                {
                    Value = "A HREF Link"
                }
            };
            _db.Add(dbItem);
            _db.Add(dbDatsource);

            var dsItem = _db.GetItem(dbDatsource.ID);
            Context.Item = _db.GetItem(dbItem.ID);

            var testSite = SetFakeSitecoreContext(true);
            testSite.SetDisplayMode(DisplayMode.Edit, DisplayModeDuration.Remember);

            using (new SiteContextSwitcher(testSite))
            {
                using (RenderingContext.EnterContext(new Rendering() { Item = dsItem, DataSource = dsItem.ID.ToString() }))
                {
                    // Act
                    var result = marketingMediaCardService.GetMarketingMediaCardsData();

                    // Assert
                    Assert.True(Context.PageMode.IsExperienceEditor);
                    Assert.NotNull(result.MarketingMediaItem);
                    Assert.Equal(dsItem.ID.ToString(), RenderingContext.CurrentOrNull.Rendering.DataSource);
                    Assert.Null(result.MarketingMediaItems);
                    Assert.Null(result.EmptyComponentMessage);
                }
            }
        }

        [Fact]
        public void GetMarketingMediaItemsData_NoLinkValue_ReturnsNoItem()
        {
            // Arrange
            var dbItem = new DbItem("page", ID.NewID);
            var dbDatsource = new DbItem("datsourceItem", ID.NewID)
            {
                new DbField("Link", Templates.MarketingMediaCard.Fields.Link)
                {
                    Value = ""
                }
            };
            _db.Add(dbItem);
            _db.Add(dbDatsource);

            var dsItem = _db.GetItem(dbDatsource.ID);
            Context.Item = _db.GetItem(dbItem.ID);

            var testSite = SetFakeSitecoreContext();

            using (new SiteContextSwitcher(testSite))
            {
                using (RenderingContext.EnterContext(new Rendering() { Item = dsItem, DataSource = dsItem.ID.ToString() }))
                {
                    // Act
                    var result = marketingMediaCardService.GetMarketingMediaCardsData();

                    // Assert
                    Assert.False(Context.PageMode.IsExperienceEditor);
                    Assert.Null(result.MarketingMediaItem);
                    Assert.Null(result.MarketingMediaItems);
                    Assert.Null(result.EmptyComponentMessage);
                }
            }
        }

        [Fact]
        public void GetMarketingMediaItemsData_ExperienceEditorMode_NoLinkValue_ReturnsItem()
        {
            // Arrange
            var dbItem = new DbItem("page", ID.NewID);
            var dbDatsource = new DbItem("datsourceItem", ID.NewID)
            {
                new DbField("Link", Templates.MarketingMediaCard.Fields.Link)
                {
                    Value = ""
                }
            };
            _db.Add(dbItem);
            _db.Add(dbDatsource);

            var dsItem = _db.GetItem(dbDatsource.ID);
            Context.Item = _db.GetItem(dbItem.ID);

            var testSite = SetFakeSitecoreContext(true);
            testSite.SetDisplayMode(DisplayMode.Edit, DisplayModeDuration.Remember);

            using (new SiteContextSwitcher(testSite))
            {
                using (RenderingContext.EnterContext(new Rendering() { Item = dsItem, DataSource = dsItem.ID.ToString() }))
                {
                    // Act
                    var result = marketingMediaCardService.GetMarketingMediaCardsData();

                    // Assert
                    Assert.True(Context.PageMode.IsExperienceEditor);
                    Assert.NotNull(result.MarketingMediaItem);
                    Assert.Equal(dsItem.ID.ToString(), RenderingContext.CurrentOrNull.Rendering.DataSource);
                    Assert.Null(result.MarketingMediaItems);
                    Assert.Null(result.EmptyComponentMessage);
                }
            }
        }

        [Fact]
        public void GetMarketingMediaItemsData_IsMhpProperty_ReturnsValues()
        {
            // Arrange
            var mMediaItem1Id = ID.NewID;
            var mMediaItem2Id = ID.NewID;
            var dbMarketingMediaItem1 = new DbItem("MarketingMediaItem1", mMediaItem1Id, Templates.MarketingMediaCard.ID)
            {
                new DbField("Link", Templates.MarketingMediaCard.Fields.Link)
                {
                    Value = "A HREF Link"
                }
            };
            var dbMarketingMediaItem2 = new DbItem("MarketingMediaItem2", mMediaItem2Id, Templates.MarketingMediaCard.ID)
            {
                new DbField("Link", Templates.MarketingMediaCard.Fields.Link)
                {
                    Value = "A HREF Link"
                }
            };

            var dbDatsource = new DbItem("MhpProperty", ID.NewID, Foundation.BaseTemplates.Templates.MyHomePlusPages.MyHomePlusPropertyPage)
            {
                new DbField("MarketingMediaCards", Foundation.BaseTemplates.Templates.MyHomePlusProperty.Fields.MarketingMediaCards)
                {
                    Value = $"{mMediaItem1Id}|{mMediaItem2Id}"
                }
            };

            _db.Add(dbDatsource);
            _db.Add(dbMarketingMediaItem1);
            _db.Add(dbMarketingMediaItem2);

            var dsItem = _db.GetItem(dbDatsource.ID);
            Context.Item = _db.GetItem(dsItem.ID);

            var testSite = SetFakeSitecoreContext();

            using (new SiteContextSwitcher(testSite))
            {
                using (RenderingContext.EnterContext(new Rendering() { Item = dsItem, DataSource = dsItem.ID.ToString() }))
                {
                    // Act
                    var result = marketingMediaCardService.GetMarketingMediaCardsData();

                    // Assert
                    Assert.False(Context.PageMode.IsExperienceEditor);
                    Assert.Equal(2, result.MarketingMediaItems.Count);
                    Assert.Null(result.MarketingMediaItem);
                    Assert.Null(result.EmptyComponentMessage);
                }
            }
        }

        [Fact]
        public void GetMarketingMediaItemsData_IsMhpProperty_ExperienceEditorMode_ReturnsValues()
        {
            // Arrange
            var mMediaItem1Id = ID.NewID;
            var mMediaItem2Id = ID.NewID;
            var dbMarketingMediaItem1 = new DbItem("MarketingMediaItem1", mMediaItem1Id, Templates.MarketingMediaCard.ID)
            {
                new DbField("Link", Templates.MarketingMediaCard.Fields.Link)
                {
                    Value = "A HREF Link"
                }
            };
            var dbMarketingMediaItem2 = new DbItem("MarketingMediaItem2", mMediaItem2Id, Templates.MarketingMediaCard.ID)
            {
                new DbField("Link", Templates.MarketingMediaCard.Fields.Link)
                {
                    Value = "A HREF Link"
                }
            };

            var dbDatsource = new DbItem("MhpProperty", ID.NewID, Foundation.BaseTemplates.Templates.MyHomePlusPages.MyHomePlusPropertyPage)
            {
                new DbField("MarketingMediaCards", Foundation.BaseTemplates.Templates.MyHomePlusProperty.Fields.MarketingMediaCards)
                {
                    Value = $"{mMediaItem1Id}|{mMediaItem2Id}"
                }
            };

            _db.Add(dbDatsource);
            _db.Add(dbMarketingMediaItem1);
            _db.Add(dbMarketingMediaItem2);

            var dsItem = _db.GetItem(dbDatsource.ID);
            Context.Item = _db.GetItem(dsItem.ID);

            var testSite = SetFakeSitecoreContext(true);
            testSite.SetDisplayMode(DisplayMode.Edit, DisplayModeDuration.Remember);

            using (new SiteContextSwitcher(testSite))
            {
                using (RenderingContext.EnterContext(new Rendering() { Item = dsItem, DataSource = dsItem.ID.ToString() }))
                {
                    // Act
                    var result = marketingMediaCardService.GetMarketingMediaCardsData();

                    // Assert
                    Assert.True(Context.PageMode.IsExperienceEditor);
                    Assert.Equal(2, result.MarketingMediaItems.Count);
                    Assert.Null(result.MarketingMediaItem);
                    Assert.Null(result.EmptyComponentMessage);
                }
            }
        }

        [Fact]
        public void GetMarketingMediaItemsData_IsMhpProperty_ReturnsOneItem()
        {
            // Arrange
            var mMediaItem1Id = ID.NewID;
            var mMediaItem2Id = ID.NewID;
            var dbMarketingMediaItem1 = new DbItem("MarketingMediaItem1", mMediaItem1Id, Templates.MarketingMediaCard.ID)
            {
                new DbField("Link", Templates.MarketingMediaCard.Fields.Link)
                {
                    Value = "A HREF Link"
                }
            };
            var dbMarketingMediaItem2 = new DbItem("MarketingMediaItem2", mMediaItem2Id, Templates.MarketingMediaCard.ID)
            {
                new DbField("Link", Templates.MarketingMediaCard.Fields.Link)
                {
                    Value = ""
                }
            };

            var dbDatsource = new DbItem("MhpProperty", ID.NewID, Foundation.BaseTemplates.Templates.MyHomePlusPages.MyHomePlusPropertyPage)
            {
                new DbField("MarketingMediaCards", Foundation.BaseTemplates.Templates.MyHomePlusProperty.Fields.MarketingMediaCards)
                {
                    Value = $"{mMediaItem1Id}|{mMediaItem2Id}"
                }
            };

            _db.Add(dbDatsource);
            _db.Add(dbMarketingMediaItem1);
            _db.Add(dbMarketingMediaItem2);

            var dsItem = _db.GetItem(dbDatsource.ID);
            Context.Item = _db.GetItem(dsItem.ID);

            var testSite = SetFakeSitecoreContext();

            using (new SiteContextSwitcher(testSite))
            {
                using (RenderingContext.EnterContext(new Rendering() { Item = dsItem, DataSource = dsItem.ID.ToString() }))
                {
                    // Act
                    var result = marketingMediaCardService.GetMarketingMediaCardsData();

                    // Assert
                    Assert.False(Context.PageMode.IsExperienceEditor);
                    Assert.Single(result.MarketingMediaItems);
                    Assert.Null(result.MarketingMediaItem);
                    Assert.Null(result.EmptyComponentMessage);
                }
            }
        }

        [Fact]
        public void GetMarketingMediaItemsData_IsMhpProperty_ExperienceEditorMode_NoLink_ReturnsAllItems()
        {
            // Arrange
            var mMediaItem1Id = ID.NewID;
            var mMediaItem2Id = ID.NewID;
            var dbMarketingMediaItem1 = new DbItem("MarketingMediaItem1", mMediaItem1Id, Templates.MarketingMediaCard.ID)
            {
                new DbField("Link", Templates.MarketingMediaCard.Fields.Link)
                {
                    Value = ""
                }
            };
            var dbMarketingMediaItem2 = new DbItem("MarketingMediaItem2", mMediaItem2Id, Templates.MarketingMediaCard.ID)
            {
                new DbField("Link", Templates.MarketingMediaCard.Fields.Link)
                {
                    Value = ""
                }
            };

            var dbDatsource = new DbItem("MhpProperty", ID.NewID, Foundation.BaseTemplates.Templates.MyHomePlusPages.MyHomePlusPropertyPage)
            {
                new DbField("MarketingMediaCards", Foundation.BaseTemplates.Templates.MyHomePlusProperty.Fields.MarketingMediaCards)
                {
                    Value = $"{mMediaItem1Id}|{mMediaItem2Id}"
                }
            };

            _db.Add(dbDatsource);
            _db.Add(dbMarketingMediaItem1);
            _db.Add(dbMarketingMediaItem2);

            var dsItem = _db.GetItem(dbDatsource.ID);
            Context.Item = _db.GetItem(dsItem.ID);

            var testSite = SetFakeSitecoreContext(true);
            testSite.SetDisplayMode(DisplayMode.Edit, DisplayModeDuration.Remember);

            using (new SiteContextSwitcher(testSite))
            {
                using (RenderingContext.EnterContext(new Rendering() { Item = dsItem, DataSource = dsItem.ID.ToString() }))
                {
                    // Act
                    var result = marketingMediaCardService.GetMarketingMediaCardsData();

                    // Assert
                    Assert.True(Context.PageMode.IsExperienceEditor);
                    Assert.Equal(2, result.MarketingMediaItems.Count);
                    Assert.Null(result.MarketingMediaItem);
                    Assert.Null(result.EmptyComponentMessage);
                }
            }
        }

        [Fact]
        public void GetMarketingMediaItemsData_IsMhpProperty_ReturnsNoValues()
        {
            // Arrange
            var dbDatsource = new DbItem("MhpProperty", ID.NewID, Foundation.BaseTemplates.Templates.MyHomePlusPages.MyHomePlusPropertyPage);
            _db.Add(dbDatsource);

            var dsItem = _db.GetItem(dbDatsource.ID);
            Context.Item = _db.GetItem(dsItem.ID);

            var testSite = SetFakeSitecoreContext();

            using (new SiteContextSwitcher(testSite))
            {
                using (RenderingContext.EnterContext(new Rendering() { Item = dsItem, DataSource = dsItem.ID.ToString() }))
                {
                    _substituteDictionary.Dictionary("/EmptyComponent", "EmptyComponent").ReturnsForAnyArgs(emptyComponentMessage);

                    // Act
                    var result = marketingMediaCardService.GetMarketingMediaCardsData();

                    // Assert
                    Assert.False(Context.PageMode.IsExperienceEditor);
                    Assert.Equal(emptyComponentMessage, result.EmptyComponentMessage);
                    Assert.Null(result.MarketingMediaItems);
                    Assert.Null(result.MarketingMediaItem);
                }
            }
        }

        [Fact]
        public void GetMarketingMediaItemsData_IsMhpProperty_ExperienceEditorMode_ReturnsNoValues()
        {
            // Arrange
            var dbDatsource = new DbItem("MhpProperty", ID.NewID, Foundation.BaseTemplates.Templates.MyHomePlusPages.MyHomePlusPropertyPage);
            _db.Add(dbDatsource);

            var dsItem = _db.GetItem(dbDatsource.ID);
            Context.Item = _db.GetItem(dsItem.ID);

            var testSite = SetFakeSitecoreContext(true);
            testSite.SetDisplayMode(DisplayMode.Edit, DisplayModeDuration.Remember);

            using (new SiteContextSwitcher(testSite))
            {
                using (RenderingContext.EnterContext(new Rendering() { Item = dsItem, DataSource = dsItem.ID.ToString() }))
                {
                    _substituteDictionary.Dictionary("/EmptyComponent", "EmptyComponent").ReturnsForAnyArgs(emptyComponentMessage);

                    // Act
                    var result = marketingMediaCardService.GetMarketingMediaCardsData();

                    // Assert
                    Assert.True(Context.PageMode.IsExperienceEditor);
                    Assert.Equal(emptyComponentMessage, result.EmptyComponentMessage);
                    Assert.Null(result.MarketingMediaItems);
                    Assert.Null(result.MarketingMediaItem);
                }
            }
        }

        private static FakeSiteContext SetFakeSitecoreContext(bool experienceEditorMode = false)
        {
            var stringDictionary = new StringDictionary();
            stringDictionary.Add("name", "website");
            stringDictionary.Add("rootPath", "/sitecore/content");
            if (experienceEditorMode)
            {
                stringDictionary.Add("database", "master");
                stringDictionary.Add("masterDatabase", "master");
                stringDictionary.Add("enableWebEdit", "true");
            }
            else
            {
                stringDictionary.Add("database", "web");
                stringDictionary.Add("masterDatabase", "web");
            }

            return new FakeSiteContext(stringDictionary);
        }
    }
}