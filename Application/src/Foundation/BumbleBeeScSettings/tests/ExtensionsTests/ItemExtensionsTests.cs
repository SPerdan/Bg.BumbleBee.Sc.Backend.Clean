using BG.Foundation.BumbleBeeScSettings.Extensions;
using Sitecore;
using Sitecore.Collections;
using Sitecore.Data;
using Sitecore.Data.Fields;
using Sitecore.FakeDb;
using Sitecore.FakeDb.Sites;
using Sitecore.Links;
using Sitecore.Mvc.Presentation;
using Sitecore.Sites;
using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using Xunit;

namespace BG.Foundation.BumbleBeeScSettings.Tests.ExtensionsTests
{
    public class ItemExtensionsTests : IDisposable
    {
        private readonly Db _db;


        public ItemExtensionsTests()
        {
            _db = new Db();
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

        [Theory]
        [MemberData(nameof(GetOptions))]
        public void UrlNoOptions_Default_ReturnsString(UrlOptions options)
        {
            var dbItem = new DbItem("TestItem", new ID());
            _db.Add(dbItem);

            var result = _db.GetItem(dbItem.ID).Url(options);

            Assert.NotEmpty(result);
        }

        public static IEnumerable<object[]> GetOptions()
        {
            var data = new List<object[]>
            {
                new object[] { new UrlOptions { AlwaysIncludeServerUrl = true } },
                new object[] { null }
            };

            return data;
        }

        [Fact]
        public void Url_NullItem_ThrowsException()
        {
            var item = _db.GetItem(new ID());

            Assert.Throws<ArgumentNullException>(() => item.Url());
        }

        [Fact]
        public void HasLayout_Default_ReturnsBool()
        {
            // Arrange
            // set Layout on Item
            var dbItem = new DbItem("TestItem", new ID())
            {
                { FieldIDs.LayoutField, SetLayout(_db) }
            };

            _db.Add(dbItem);

            // Act
            var result = _db.GetItem(dbItem.ID).HasLayout();

            // Assert
            Assert.True(result);
        }

        [Theory]
        [MemberData(nameof(GetItems))]
        public void GetItemByPath_Default_ReturnsItem(DbItem item)
        {
            if (item != null)
            {
                _db.Add(item);
            }

            var testItem = item != null ? _db.GetItem(item.ID) : null;

            var siteContext = GetSiteContext();

            using (new SiteContextSwitcher(siteContext))
            {
                var result = ItemExtensions.GetItemByPath("/TestItem");

                Assert.Equal(testItem, result);
            }
        }

        [Theory]
        [MemberData(nameof(GetItems))]
        public void GetItemById_Default_ReturnsItem(DbItem item)
        {
            if (item != null)
            {
                _db.Add(item);
            }

            var testItem = item != null ? _db.GetItem(item.ID) : null;
            var itemId = item != null ? item.ID : new ID();

            var siteContext = GetSiteContext();

            using (new SiteContextSwitcher(siteContext))
            {
                var result = ItemExtensions.GetItemById(itemId);

                Assert.Equal(testItem, result);
            }
        }

        [Theory]
        [MemberData(nameof(GetItems))]
        public void GetHomeItemByPath_Default_ReturnsString(DbItem item)
        {
            if (item != null)
            {
                _db.Add(item);
            }

            var testItem = item != null ? _db.GetItem(item.ID) : null;

            var siteContext = new FakeSiteContext(new StringDictionary()
            {
                ["rootPath"] = item != null ? "/sitecore/content/TestItem" : string.Empty,
                ["database"] = "master"
            });

            using (new SiteContextSwitcher(siteContext))
            {
                var result = ItemExtensions.GetHomeItemByPath();

                Assert.Equal(testItem, result);
            }
        }

        public static IEnumerable<object[]> GetItems()
        {
            var dbItem = new DbItem("TestItem", new ID())
            {
                new DbField("DomainUrl", Templates.Home.Fields.DomainUrlId)
                {
                    Value = "dev.berkeley.local"
                }
            };

            var data = new List<object[]>
            {
                new object[] { dbItem },
                new object[] { null }
            };

            return data;
        }

        [Theory]
        [InlineData("external")]
        [InlineData("internal")]
        [InlineData("media")]
        [InlineData("javascript")]
        [InlineData("anchor")]
        [InlineData("mailto")]
        [InlineData("test")]
        public void GetLinks_Default_ReturnItem(string fieldType)
        {
            var testItemId = ID.NewID;
            var testLinkItemId = ID.NewID;
            var linkFieldId = ID.NewID;
            DbLinkField dbLinkField;
            switch (fieldType.ToLower())
            {
                case "internal":
                    dbLinkField = new DbLinkField("linkFieldName", linkFieldId)
                    {
                        LinkType = fieldType,
                        TargetID = testLinkItemId,
                        Text = "test",
                        Title = "test"
                    };
                    break;

                case "media":
                    string imageUrl = "~/media/myimage.ashx";

                    dbLinkField = new DbLinkField("linkFieldName", linkFieldId)
                    {
                        LinkType = fieldType,
                        Target = imageUrl,
                        Text = "test",
                        Title = "test"
                    };

                    Assert.NotNull(dbLinkField.Url);
                    break;
                case "external":
                    dbLinkField = new DbLinkField("linkFieldName", linkFieldId)
                    {
                        LinkType = fieldType,
                        Url = "http://google.com",
                        Text = "test",
                        Title = "test"
                    };
                    Assert.Equal("http://google.com", dbLinkField.Url);
                    break;

                case "anchor":
                    dbLinkField = new DbLinkField("linkFieldName", linkFieldId)
                    {
                        LinkType = fieldType,
                        Url = "http://google.com",
                        Anchor = "#test"
                    };
                    Assert.Equal("http://google.com", dbLinkField.Url);
                    Assert.Equal("#test", dbLinkField.Anchor);
                    break;
                case "mailto":
                    dbLinkField = new DbLinkField("linkFieldName", linkFieldId)
                    {
                        LinkType = fieldType,
                        Url = "mailto:a@a.a"
                    };
                    Assert.Equal("mailto:a@a.a", dbLinkField.Url);
                    break;
                case "javascript":
                    dbLinkField = new DbLinkField("linkFieldName", linkFieldId)
                    {
                        LinkType = fieldType,
                        Url = "javascript:js"
                    };
                    Assert.NotNull(dbLinkField.Url);
                    break;
                default:
                    dbLinkField = new DbLinkField("linkFieldName", linkFieldId)
                    {
                        LinkType = fieldType,
                        Url = "http://google.com"
                    };
                    break;
            }

            var dbTargetLinkItem = new DbItem("TestLinkItem", testLinkItemId);

            var dbTestItem = new DbItem("TestItem", testItemId)
                    {
                        dbLinkField
                    };

            _db.Add(dbTestItem);
            _db.Add(dbTargetLinkItem);

            var testItem = _db.GetItem(dbTestItem.ID);

            //Assert
            Assert.Equal(fieldType, dbLinkField.LinkType);
            Assert.NotNull(testItem.LinkFieldUrl(linkFieldId));
            Assert.NotNull(testItem.GetLinkWithProperties(linkFieldId));
        }

        [Fact]
        public void LinkFieldUrl_Default_ReturnsNull()
        {
            var linkFieldId = ID.NewID;
            var item = _db.GetItem(new ID());
            var result = item.LinkFieldUrl(linkFieldId);
            Assert.Null(result);
        }

        [Fact]
        public void GetLinkWithProperties_Default_ReturnsNull()
        {
            var linkFieldId = ID.NewID;
            var item = _db.GetItem(new ID());
            var result = item.GetLinkWithProperties(linkFieldId);
            Assert.Null(result);
        }

        [Fact]
        public void IdHashAsInt_Default_ReturnsValue()
        {
            var itemId = ID.NewID;
            var dbTargetItem = new DbItem("TestItem", itemId);
            _db.Add(dbTargetItem);

            var item = _db.GetItem(itemId);

            var hash = MD5.Create().ComputeHash(Encoding.UTF8.GetBytes(item.ID.ToString()));
            var testValue = Math.Abs(BitConverter.ToInt32(hash, 0));

            var result = item.IdHashAsInt();

            // Assert
            Assert.Equal(testValue, result);
        }

        [Fact]
        public void GetItemRelativePath_Default_ReturnsValue()
        {
            var dbHomeItem = new DbItem("Home", ID.NewID);
            _db.Add(dbHomeItem);

            var homeItem = _db.GetItem(dbHomeItem.ID);

            var siteContext = GetSiteContext();

            using (new SiteContextSwitcher(siteContext))
            {
                var result = ItemExtensions.GetItemRelativePath(homeItem);

                Assert.NotEmpty(result);
            }
        }

        [Fact]
        public void GetItemRelativePath_NoContextSite_ReturnsValue()
        {
            var dbHomeItem = new DbItem("Home", ID.NewID);
            _db.Add(dbHomeItem);

            var homeItem = _db.GetItem(dbHomeItem.ID);

            var result = ItemExtensions.GetItemRelativePath(homeItem);
            Assert.NotEmpty(result);
        }

        [Fact]
        public void GetDomainUrlFromRoot_Default_ReturnsValue()
        {
            const string expectedValue = "https://dev.berkeley.local";
            var dbItem = new DbItem("TestItem", new ID())
            {
                new DbField("DomainUrl", Templates.Home.Fields.DomainUrlId)
                {
                    Value = "dev.berkeley.local"
                }
            };
            _db.Add(dbItem);

            var siteContext = GetSiteContext("/testItem");

            using (new SiteContextSwitcher(siteContext))
            {
                var result = ItemExtensions.GetDomainUrlFromRoot();

                Assert.Equal(expectedValue, result);
            }
        }

        [Fact]
        public void GetDomainUrlFromRoot_NoHttpsScheme_ReturnsValue()
        {
            const string expectedValue = "https://dev.berkeley.local";
            var dbItem = new DbItem("TestItem", new ID())
            {
                new DbField("DomainUrl", Templates.Home.Fields.DomainUrlId)
                {
                    Value = "dev.berkeley.local"
                }
            };
            _db.Add(dbItem);

            var siteContext = GetSiteContext("/testItem", hasHttpsScheme: false);

            using (new SiteContextSwitcher(siteContext))
            {
                var result = ItemExtensions.GetDomainUrlFromRoot();

                Assert.Equal(expectedValue, result);
            }
        }

        [Fact]
        public void GetDomainUrlFromRoot_NullRoot_ReturnsValue()
        {
            const string targetHostName = "dev.berkeley.local";
            const string expectedValue = "https://dev.berkeley.local";

            var siteContext = GetSiteContext("/testItem", targetHostName);

            using (new SiteContextSwitcher(siteContext))
            {
                var result = ItemExtensions.GetDomainUrlFromRoot();

                Assert.Equal(expectedValue, result);
            }
        }

        [Fact]
        public void GetReferencedItem_Default_ReturnsItem()
        {
            // Arrange
            var fieldId = BaseTemplates.Templates.GroupWebsiteHomePage.Fields.RedirectAfterSave;
            var siteContext = GetSiteContext("/BGTenant");

            using (new SiteContextSwitcher(siteContext))
            {
                SetSitecoreReferencedItems();

                // Act
                var result = ItemExtensions.GetReferencedItem(fieldId, "RedirectSettings");

                // Assert
                Assert.NotNull(result);
            }
        }

        [Fact]
        public void GetReferencedItem_Default_ReturnsNull()
        {
            var siteContext = GetSiteContext("/BGTenant");

            using (new SiteContextSwitcher(siteContext))
            {
                SetSitecoreReferencedItems();
                // Act
                var result = ItemExtensions.GetReferencedItem(ID.NewID, string.Empty);

                // Assert
                Assert.Null(result);
            }
        }

        [Fact]
        public void GetPageUrlFromReferencedItem_Default_ReturnsItem()
        {
            // Arrange
            var fieldId = BaseTemplates.Templates.GroupWebsiteHomePage.Fields.RedirectAfterSave;
            var siteContext = GetSiteContext("/BGTenant");
            using (new SiteContextSwitcher(siteContext))
            {
                SetSitecoreReferencedItems();
                // Act
                var result = ItemExtensions.GetPageUrlFromReferencedItem(fieldId, "RedirectSettings");

                // Assert
                Assert.NotNull(result);
            }
        }

        [Fact]
        public void GetPageUrlFromReferencedItem_Default_ReturnsDefault()
        {
            //Arrange
            var siteContext = GetSiteContext("/BGTenant");
            const string expected = "/";

            using (new SiteContextSwitcher(siteContext))
            {
                SetSitecoreReferencedItems();
                // Act
                var result = ItemExtensions.GetPageUrlFromReferencedItem(ID.NewID, string.Empty);

                // Assert
                Assert.Equal(result, expected);
            }
        }

        [Fact]
        public void GetItemDate_Default_ReturnsDefaultDate()
        {
            var item = _db.GetItem(new ID());

            var result = item.GetItemDate(new ID(), new ID());

            Assert.Equal(new DateTime(), result);
        }

        [Fact]
        public void GetItemDate_ReturnsDateFromPrimaryField()
        {
            //Arrange
            var primaryFieldId = new ID();
            var fallbackFieldId = new ID();
            var primaryFieldValue = "20120319T100000Z";
            var dbItem = new DbItem("Item", new ID())
            {
                new DbField("PrimaryField", primaryFieldId)
                {
                    Value = primaryFieldValue,
                    Type = "DateField"
                },
                new DbField("FallbackField", fallbackFieldId)
                {
                    Value = "20200623T080000Z",
                    Type = "DateField"
                },
            };

            _db.Add(dbItem);
            var item = _db.GetItem(dbItem.ID);

            //Act
            var result = item.GetItemDate(primaryFieldId, fallbackFieldId);

            //Assert
            Assert.Equal(DateUtil.ToServerTime(DateUtil.IsoDateToDateTime(primaryFieldValue)), result);
        }

        [Fact]
        public void GetItemDate_ReturnsDateFromFallbackField()
        {
            //Arrange
            var primaryFieldId = new ID();
            var fallbackFieldId = new ID();
            const string fallbackFieldValue = "20200623T080000Z";
            var dbItem = new DbItem("Item", new ID())
            {
                new DbField("PrimaryField", primaryFieldId)
                {
                    Value = "",
                    Type = "DateField"
                },
                new DbField("FallbackField", fallbackFieldId)
                {
                    Value = fallbackFieldValue,
                    Type = "DateField"
                },
            };

            _db.Add(dbItem);
            var item = _db.GetItem(dbItem.ID);

            //Act
            var result = item.GetItemDate(primaryFieldId, fallbackFieldId);

            //Assert
            Assert.Equal(DateUtil.ToServerTime(DateUtil.IsoDateToDateTime(fallbackFieldValue)), result);
        }

        [Fact]
        public void GetItemDate_ReturnsDefaultDateWhenNoProperFields()
        {
            var dbItem = new DbItem("Item", new ID());

            _db.Add(dbItem);
            var item = _db.GetItem(dbItem.ID);

            //Act
            var result = item.GetItemDate(new ID(), new ID());

            //Assert
            Assert.Equal(new DateTime(), result);
        }

        [Fact]
        public void IsMyHomePlusItem_Default_ReturnsTrue()
        {
            var dbItem = new DbItem("MyHomePlusItem", ID.NewID, BaseTemplates.Templates.MyHomePlusPages.MyHomePlusGenericPage);
            _db.Add(dbItem);

            var result = ItemExtensions.IsMyHomePlusItem(_db.GetItem(dbItem.ID));

            Assert.True(result);
        }

        [Fact]
        public void IsMyHomePlusItem_Default_ReturnsFalse()
        {
            var dbItem = new DbItem("MyHomePlusItem", ID.NewID);
            _db.Add(dbItem);

            var result = ItemExtensions.IsMyHomePlusItem(_db.GetItem(dbItem.ID));

            Assert.False(result);
        }

        [Fact]
        public void IsMyHomePlusItem_NullItem_ReturnsFalse()
        {
            var result = ItemExtensions.IsMyHomePlusItem(null);

            Assert.False(result);
        }

        [Fact]
        public void TryGetFieldValue_Default_ReturnsFalse()
        {
            var dbItem = new DbItem("someItem", ID.NewID, BaseTemplates.Templates.LayoutTheme.TemplateId);
            _db.Add(dbItem);
            var item = _db.GetItem(dbItem.ID);

            var result = item.TryGetFieldValue(ID.NewID, out _);

            Assert.False(result);
        }

        [Fact]
        public void TryGetFieldValue_Default_ReturnsTrue()
        {
            var fieldId = ID.NewID;
            const string stringValue = "testValue";
            var dbItem = new DbItem("someItem", ID.NewID, ID.NewID){
                new DbField("fieldValue", fieldId )
                {
                    Value = stringValue
                }
            };
            var dbParentItem = new DbItem("parentItem", ID.NewID, BaseTemplates.Templates.LayoutTheme.TemplateId)
            {
                dbItem
            };

            _db.Add(dbParentItem);
            var item = _db.GetItem(dbItem.ID);

            var result = item.TryGetFieldValue(fieldId, out _);

            Assert.True(result);
        }

        [Theory]
        [InlineData("")]
        [InlineData("testValue")]
        public void TryGetFieldValue_CheckParentForField_ReturnsResult(string testValue)
        {
            var fieldId = ID.NewID;
            var dbItem = new DbItem("someItem", ID.NewID, ID.NewID);
            var dbLayout = new DbItem("layoutItem", ID.NewID, BaseTemplates.Templates.LayoutTheme.TemplateId)
            {
                new DbItem("parentItem", ID.NewID)
                {
                    dbItem,
                    new DbField("fieldValue", fieldId )
                    {
                        Value = testValue
                    }
                }
            };

            _db.Add(dbLayout);
            var item = _db.GetItem(dbItem.ID);

            var result = item.TryGetFieldValue(fieldId, out _);

            if (string.IsNullOrWhiteSpace(testValue))
            {
                Assert.False(result);
            }
            else
            {
                Assert.True(result);
            }
        }

        [Fact]
        public void GetAncestorItem_Default_ReturnsNotNull()
        {
            var templateId = ID.NewID;
            var dbPropertyItem = new DbItem("Property-p005-0005-A346", ID.NewID);

            var dbDevelopmentItem = new DbItem("Development", ID.NewID, templateId)
            {
                new DbItem("Properties", ID.NewID)
                {
                    new DbItem("props", ID.NewID)
                    {
                        dbPropertyItem
                    }
                }
            };
            _db.Add(dbDevelopmentItem);

            var result = ItemExtensions.GetAncestorItem(_db.GetItem(dbPropertyItem.ID), templateId);

            Assert.NotNull(result);
        }

        [Fact]
        public void IsOfTemplate_Default_ReturnsTrue()
        {
            var templateId = ID.NewID;

            var dbDevelopmentItem = new DbItem("Development", ID.NewID, templateId);
            _db.Add(dbDevelopmentItem);

            var result = ItemExtensions.IsOfTemplate(_db.GetItem(dbDevelopmentItem.ID), templateId);

            Assert.True(result);
        }

        [Fact]
        public void GetRenderingDataSourceItem_Default_ReturnsNotNull()
        {
            var dbDatsource = new DbItem("datsourceItem", ID.NewID);
            _db.Add(dbDatsource);

            var dsItem = _db.GetItem(dbDatsource.ID);

            using (RenderingContext.EnterContext(new Rendering() { Item = dsItem }))
            {

                var result = ItemExtensions.GetRenderingDataSourceItem();
                Assert.NotNull(result);
            }
        }

        [Fact]
        public void GetRenderingDataSourceItem_Default_ReturnsNull()
        {
            var result = ItemExtensions.GetRenderingDataSourceItem();
            Assert.Null(result);
        }

        [Fact]
        public void GetRenderingDatasourceField_Default_ReturnsNotNull()
        {
            var dbItem = new DbItem("page", ID.NewID);
            var dbDatsource = new DbItem("datsourceItem", ID.NewID);
            _db.Add(dbItem);
            _db.Add(dbDatsource);

            var dsItem = _db.GetItem(dbDatsource.ID);
            var item = _db.GetItem(dbItem.ID);
            Context.Item = item;

            using (RenderingContext.EnterContext(new Rendering() { Item = dsItem, DataSource = dsItem.ID.ToString() }))
            {
                var result = ItemExtensions.GetRenderingDatasourceField();

                Assert.NotNull(result);
                Assert.Equal(dsItem.ID.ToString(), RenderingContext.CurrentOrNull.Rendering.DataSource);
            }
        }

        [Fact]
        public void GetRenderingDatasourceField_Default_ReturnsEmpty()
        {
            var result = ItemExtensions.GetRenderingDatasourceField();
            Assert.Empty(result);
        }

        [Fact]
        public void GetMultilistItems_Default_ReturnsNotNull()
        {
            var multiListFieldId = ID.NewID;
            var dbItem = new DbItem("mlItem", ID.NewID);
            var dbDataSourceItem = new DbItem("Item", ID.NewID)
            {
                new DbField("multiListField", multiListFieldId)
                {
                    Value = dbItem.ID.ToString(),
                    Type = "MultilistField"
                }
            };
            _db.Add(dbItem);
            _db.Add(dbDataSourceItem);
            var dsItem = _db.GetItem(dbDataSourceItem.ID);

            var result = ItemExtensions.GetMultilistItems(dsItem, multiListFieldId);
            Assert.NotNull(result);
        }

        [Fact]
        public void GetMultilistItems_Default_ReturnsNewListOfItems()
        {
            var dsItem = _db.GetItem(ID.NewID);

            var result = ItemExtensions.GetMultilistItems(dsItem, ID.NewID);
            Assert.Empty(result);
        }

        [Fact]
        public void GetItemMonthYearDate_Default_ReturnsValue()
        {
            const string expectedValue = "April-2021";
            var fieldId = ID.NewID;
            var dbItem = new DbItem("Item", ID.NewID)
            {
                new DbField("Date", fieldId)
                {
                    Value = "20210409T131600Z"
                }
            };
            _db.Add(dbItem);
            var item = _db.GetItem(dbItem.ID);

            var result = item.GetItemMonthYearDate(fieldId);

            Assert.NotNull(result);
            Assert.NotEmpty(result);
            Assert.Equal(expectedValue, result);
        }

        [Fact]
        public void GetQuarter_Default_ReturnsValue()
        {
            var fieldId = ID.NewID;
            var dbItem = new DbItem("Item", ID.NewID)
            {
                new DbField("Date", fieldId)
                {
                    Value = "20210409T131600Z"
                }
            };
            _db.Add(dbItem);
            var item = _db.GetItem(dbItem.ID);

            var result = item.GetQuarter(fieldId);

            Assert.Equal(2, result);
        }

        [Fact]
        public void GetQuarter_ThrowsException_ReturnsValue()
        {
            var dbItem = new DbItem("Item", ID.NewID);
            _db.Add(dbItem);
            var item = _db.GetItem(dbItem.ID);

            var result = item.GetQuarter(ID.Null);

            Assert.Equal(0, result);
        }

        [Fact]
        public void GetItemYear_Default_ReturnsValue()
        {
            var fieldId = ID.NewID;
            var dbItem = new DbItem("Item", ID.NewID)
            {
                new DbField("Date", fieldId)
                {
                    Value = "20210409T131600Z"
                }
            };
            _db.Add(dbItem);
            var item = _db.GetItem(dbItem.ID);

            var result = item.GetItemYear(fieldId);

            Assert.Equal(2021, result);
        }

        [Fact]
        public void GetItemCurrentLanguage_Default_ReturnsValue()
        {
            const string expectedLanguage = "en";
            var dbItem = new DbItem("Item", ID.NewID);
            _db.Add(dbItem);
            var item = _db.GetItem(dbItem.ID);

            var result = ItemExtensions.GetItemCurrentLanguage(item);

            Assert.NotEmpty(result);
            Assert.Equal(expectedLanguage, result);
        }

        [Fact]
        public void GetLinkFieldTargetItem_Default_ReturnsValue()
        {
            var testLinkItemId = ID.NewID;

            var dbTargetItem = new DbItem("Target Item", testLinkItemId);
            var dbItem = new DbItem("Test Item", ID.NewID)
            {
                new DbLinkField("linkFieldName", BaseTemplates.Templates.MyHomePage.Fields.HelpLink)
                {
                    LinkType = "internal",
                    TargetID = testLinkItemId,
                    Text = "test",
                    Title = "test"
                }
            };

            _db.Add(dbTargetItem);
            _db.Add(dbItem);

            var item = _db.GetItem(dbItem.ID);
            var targetItem = item.GetLinkFieldTargetItem(BaseTemplates.Templates.MyHomePage.Fields.HelpLink);

            Assert.NotNull(targetItem);
            Assert.Equal(testLinkItemId, targetItem.ID);
        }

        [Fact]
        public void GetLinkFieldTargetItem_NullField_ReturnsNull()
        {
            var dbItem = new DbItem("Test Item", ID.NewID);

            _db.Add(dbItem);

            var item = _db.GetItem(dbItem.ID);
            var targetItem = item.GetLinkFieldTargetItem(ID.Null);

            Assert.Null(targetItem);
        }

        [Fact]
        public void GetItemByPathWithoutSecurity_Default_ReturnsValue()
        {
            var dbItem = new DbItem("Test Item", ID.NewID);
            _db.Add(dbItem);

            var item = _db.GetItem(dbItem.ID);

            var siteContext = GetSiteContext();
            using (new SiteContextSwitcher(siteContext))
            {
                var result = ItemExtensions.GetItemByPathWithoutSecurity("/Test Item");

                Assert.Equal(item, result);
            }
        }

        [Fact]
        public void GetItemRelativePathFromUrlLink_NullContext_ReturnsInitialValue()
        {
            const string expectedValue = "/BGTenant/GroupWebsite/Home/Test Item";
            var dbItem = new DbItem("BGTenant", ID.NewID)
            {
                new DbItem("GroupWebsite", ID.NewID)
                {
                    new DbItem("Home", ID.NewID)
                    {
                        new DbItem("Test Item", ID.NewID)
                    }
                }
            };

            _db.Add(dbItem);

            var result = ItemExtensions.GetItemRelativePathFromUrlLink(expectedValue);
            Assert.Equal(expectedValue, result);
        }

        [Fact]
        public void GetItemRelativePathFromUrlLink_Default_ReturnsCorrectValue()
        {
            const string expectedValue = "/test item";
            const string urlLinkValue = "/BGTenant/GroupWebsite/Home/test item";
            var dbItem = new DbItem("BGTenant", ID.NewID)
            {
                new DbItem("GroupWebsite", ID.NewID)
                {
                    new DbItem("Home", ID.NewID)
                    {
                        new DbItem("Test Item", ID.NewID)
                    }
                }
            };

            _db.Add(dbItem);

            var siteContext = GetSiteContext();
            using (new SiteContextSwitcher(siteContext))
            {
                var result = ItemExtensions.GetItemRelativePathFromUrlLink(urlLinkValue);
                Assert.Equal(expectedValue, result);
            }
        }

        [Fact]
        public void ResolveDomain_NoHttpContext_ReturnsValue()
        {
            const string expectedValue = "https://dev.berkeley.local";
            var dbItem = new DbItem("TestItem", new ID())
            {
                new DbField("DomainUrl", Templates.Home.Fields.DomainUrlId)
                {
                    Value = "dev.berkeley.local"
                }
            };
            _db.Add(dbItem);

            var siteContext = GetSiteContext("/testItem");
            using (new SiteContextSwitcher(siteContext))
            {
                var result = ItemExtensions.ResolveDomain();
                Assert.Equal(expectedValue, result);
            }
        }

        [Fact]
        public void ResolveDomain_WithHttpContext_ReturnsValue()
        {
            const string expectedValue = "https://dev.preview.berkeley.local";
            SetFakeHttpContext(expectedValue);

            var dbItem = new DbItem("TestItem", new ID())
            {
                new DbField("DomainUrl", Templates.Home.Fields.DomainUrlId)
                {
                    Value = "dev.berkeley.local"
                }
            };
            _db.Add(dbItem);

            var siteContext = GetSiteContext("/testItem");
            using (new SiteContextSwitcher(siteContext))
            {
                var result = ItemExtensions.ResolveDomain();
                Assert.Equal(expectedValue, result);
            }
        }

        [Fact]
        public void CanonicalLink_DomainUrl_NoCanonicalUrlSet()
        {
            const string expectedValue = "https://scdevcdy.berkeley.local/developments";
            SetFakeHttpContext(expectedValue);

            var canonicalUrlTemplateId = new ID();
            var dbItem = new DbItem("ItemWithNoCanonical", new ID());
            _db.Add(dbItem);
            var dbItemId = _db.GetItem(dbItem.ID);

            var siteContext = GetSiteContext();
            using (new SiteContextSwitcher(siteContext))
            {
                var result = ItemExtensions.CanonicalLink("https://scdevcdy.berkeley.local", dbItemId, canonicalUrlTemplateId);
                Assert.Equal(expectedValue, result);
            }
        }

        [Fact]
        public void CanonicalLink_DomainUrl_CanonicalUrlSet()
        {
            const string expectedValue = "https://scdevcdy.berkeley.local/developments";
            SetFakeHttpContext(expectedValue);

            var targetItemName = "property";
            var targetItem = new DbItem(targetItemName, new ID());
            _db.Add(targetItem);
            var canonicalUrlTemplateId = new ID();
            var dbItem = new DbItem("ItemWithCanonical", new ID())
            {
                new DbLinkField("linkFieldName", canonicalUrlTemplateId)
                {
                    LinkType = "internal",
                    TargetID = targetItem.ID,
                    Text = "test",
                    Title = "test"
                }
            };
            _db.Add(dbItem);
            var dbItemId = _db.GetItem(dbItem.ID);

            var siteContext = GetSiteContext();
            using (new SiteContextSwitcher(siteContext))
            {
                var result = ItemExtensions.CanonicalLink("https://scdevcdy.berkeley.local", dbItemId, canonicalUrlTemplateId);
                Assert.Contains(targetItemName, result);
            }
        }

        [Fact]
        public void CanonicalLink_DomainUrl_Property()
        {
            var developmentid = ID.NewID.ToString().Replace("{", string.Empty).Replace("}", string.Empty);
            var propertyid = ID.NewID.ToString().Replace("{", string.Empty).Replace("}", string.Empty);
            var queryString = "developmentid=" + developmentid + "&propertyid=" + propertyid;

            string expectedValue = "https://scdevcdy.berkeley.local/" + queryString;
            SetFakeHttpContext(expectedValue);

            var dbPropertyItem = new DbItem("Property-p005-0005-A346", new ID(propertyid), BG.Foundation.BaseTemplates.Templates.PropertyItem.ID);

            var dbDevelopmentItem = new DbItem("Development", new ID(developmentid))
            {
                new DbItem("Properties", ID.NewID)
                {
                    new DbItem("props", ID.NewID)
                    {
                        dbPropertyItem
                    }
                }
            };
            _db.Add(dbDevelopmentItem);

            var canonicalUrlTemplateId = new ID();
            var dbItemId = _db.GetItem(dbPropertyItem.TemplateID);

            var siteContext = GetSiteContext();
            using (new SiteContextSwitcher(siteContext))
            {
                Context.Item = dbItemId;

                var result = ItemExtensions.CanonicalLink("https://scdevcdy.berkeley.local", dbItemId, canonicalUrlTemplateId);
                Assert.Equal(expectedValue, result);
            }
        }

        [Fact]
        public void CanonicalLink_DomainUrl_DevelopmentWithParameter()
        {
            var developmentid = ID.NewID.ToString().Replace("{", string.Empty).Replace("}", string.Empty);
            var queryString = "developmentid=" + developmentid;

            string expectedValue = "https://scdevcdy.berkeley.local/" + queryString;
            SetFakeHttpContext(expectedValue);

            var canonicalUrlTemplateId = new ID();
            var dbItem = new DbItem("Item", new ID());
            _db.Add(dbItem);
            var dbItemId = _db.GetItem(dbItem.ID);

            var siteContext = GetSiteContext();
            using (new SiteContextSwitcher(siteContext))
            {
                var result = ItemExtensions.CanonicalLink("https://scdevcdy.berkeley.local", dbItemId, canonicalUrlTemplateId);
                Assert.Equal(expectedValue, result);
            }
        }

        private static FakeSiteContext GetSiteContext(string extraRootPath = "", string targetHostName = "", bool hasHttpsScheme = true)
        {
            // Arrange
            return new FakeSiteContext(new StringDictionary
            {
                ["database"] = "master",
                ["rootPath"] = "/sitecore/content" + extraRootPath,
                ["startItem"] = "/Home",
                ["scheme"] = hasHttpsScheme ? "https" : string.Empty,
                ["name"] = "websiteName",
                ["targetHostName"] = targetHostName
            });
        }

        private void SetSitecoreReferencedItems()
        {
            var referencedId = ID.NewID;

            var dbItem = new DbItem("BGTenant", new ID())
            {
                new DbItem("GroupWebsite", new ID())
                {
                    new DbField("RedirectUrl", BaseTemplates.Templates.GroupWebsiteHomePage.Fields.RedirectAfterSave)
                    {
                        Value = referencedId.ToString()
                    },
                    new DbItem("Home",new ID())
                    {
                        new DbItem("TargetPage", referencedId, ID.NewID)
                        {
                            { FieldIDs.LayoutField, SetLayout(_db) }
                        }
                    }
                }
            };
            _db.Add(dbItem);
        }

        private static string SetLayout(Db db)
        {
            // Arrange
            var deviceId = new ID();
            var layoutId = new ID();

            // set Layout
            var layoutItem = new DbItem("Layout", ItemIDs.LayoutRoot, TemplateIDs.MainSection)
            {
                ParentID = ItemIDs.RootID,
                Children =
                {
                    new DbItem("Devices", ItemIDs.DevicesRoot, TemplateIDs.Node)
                    {
                        new DbItem("Default", deviceId, TemplateIDs.Device)
                        {
                            {DeviceFieldIDs.Default, "1"}
                        }
                    },
                    new DbItem("Layouts", ItemIDs.Layouts, TemplateIDs.Node)
                    {
                        new DbItem("Default", layoutId, TemplateIDs.Layout)
                    }
                }
            };

            // add layout in db
            db.Add(layoutItem);

            // mock layout field
            var templateLayout = $@" <r xmlns:xsd=""http://www.w3.org/2001/XMLSchema""><d id=""{deviceId}"" l=""{layoutId}"" /></r>";

            var renderingItemId = new ID();
            var renderingUniqueItemId = new ID();

            var itemDelta = $@" <r xmlns:p=""p"" xmlns:s=""s"" p:p=""1""><d id=""{deviceId}"">
                        <r uid=""{renderingUniqueItemId}"" s:id=""{renderingItemId}"" s:ph=""Main"" /></d></r>";

            var layout = XmlDeltas.ApplyDelta(templateLayout, itemDelta);

            Context.Device = db.GetItem(deviceId);

            return layout;
        }

        private static void SetFakeHttpContext(string url)
        {
            var httpRequest = new HttpRequest(string.Empty, url, string.Empty)
            {
                Browser = new HttpBrowserCapabilities
                {
                    Capabilities = new Dictionary<string, string> { ["browser"] = "chrome" }
                },
                ContentEncoding = new UTF8Encoding()
            };

            var httpResponse = new HttpResponse(new StringWriter());
            var httpContext = new HttpContext(httpRequest, httpResponse);

            HttpContext.Current = httpContext;
        }
    }
}
