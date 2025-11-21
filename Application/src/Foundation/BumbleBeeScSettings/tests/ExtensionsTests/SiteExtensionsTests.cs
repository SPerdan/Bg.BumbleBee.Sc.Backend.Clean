using BG.Foundation.BumbleBeeScSettings.Extensions;
using Sitecore.Collections;
using Sitecore.Data;
using Sitecore.FakeDb;
using Sitecore.FakeDb.Sites;
using Sitecore.Mvc.Presentation;
using Sitecore.Sites;
using System;
using System.Configuration;
using Xunit;

namespace BG.Foundation.BumbleBeeScSettings.Tests.ExtensionsTests
{
    public class SiteExtensionsTests : IDisposable
    {
        private readonly Db _db;

        public SiteExtensionsTests()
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
        [InlineData("0", "0")]
        [InlineData("1", "1")]
        public void GetValue_Default_ReturnsValue(string value, string expected)
        {
            // Arrange
            var dataSourceItemId = ID.NewID;
            var templatId = new ID("{5ACDFE5F-4368-4388-8DC3-9C1862091CE4}");
            var fieldId = ID.NewID;

            SetSettingsStructure(_db, value, dataSourceItemId, templatId, fieldId);
            var siteContext = SetFakeSiteContext();
            using (new SiteContextSwitcher(siteContext))
            {
                var dataSourceItem = _db.GetItem(dataSourceItemId);

                using (RenderingContext.EnterContext(new Rendering() { Item = dataSourceItem, DataSource = dataSourceItemId.ToString() }))
                {
                    // Act
                    var result = SiteExtensions.GetValue(fieldId);

                    // Assert
                    Assert.NotNull(result);
                    Assert.Equal(expected, result);
                }
            }
        }

        [Fact]
        public void GetValue_Default_ReturnsNullValue()
        {
            // Arrange
            var dataSourceItemId = ID.NewID;
            var fieldId = ID.NewID;

            var siteContext = SetFakeSiteContext();
            using (new SiteContextSwitcher(siteContext))
            {
                var dataSourceItem = _db.GetItem(dataSourceItemId);

                using (RenderingContext.EnterContext(new Rendering() { Item = dataSourceItem, DataSource = dataSourceItemId.ToString() }))
                {
                    // Act
                    var result = SiteExtensions.GetValue(fieldId);

                    // Assert
                    Assert.Null(result);
                }
            }
        }

        [Fact]
        public void GetAsset_Default_CSS_ReturnsAssetsStringValue()
        {
            var siteContext = SetFakeSiteContext();
            using (new SiteContextSwitcher(siteContext))
            {
                // Arrange
                var PackageVersion = "123";
                var cssValue = @"<link rel=""preload"" as=""style"" href=""/Assets/css/styles.min.css?v={assetVersion}"" />";
                var expected = string.Format(@"<link rel=""preload"" as=""style"" href=""/Assets/css/styles.min.css?v={0}"" />", PackageVersion);

                ConfigurationManager.AppSettings["PackageVersion"] = PackageVersion;

                var name = "Setting Item";
                var id = ID.NewID;
                var cssAssetFieldId = BG.Foundation.BaseTemplates.Templates.LayoutCss.ID;

                var dbItem = new DbItem(name, id) {
                    new DbField("CSS", cssAssetFieldId)
                    {
                        Value = cssValue,
                        Type = "Multi-Line Text"
                    }
                };

                _db.Add(dbItem);
                var settingsItem = _db.GetItem(dbItem.ID);

                // Act
                var result = SiteExtensions.GetAsset(settingsItem, cssAssetFieldId);

                // Assert
                Assert.NotNull(result);
                Assert.Equal(result, expected);
            }
        }

        [Fact]
        public void GetAsset_CSS_ReturnsEmptyStringValue()
        {
            var siteContext = SetFakeSiteContext();
            using (new SiteContextSwitcher(siteContext))
            {
                // Arrange
                var PackageVersion = "123";
                var cssValue = "";
                var expected = string.Empty;

                ConfigurationManager.AppSettings["PackageVersion"] = PackageVersion;

                var name = "Setting Item";
                var id = ID.NewID;
                var cssAssetFieldId = BG.Foundation.BaseTemplates.Templates.LayoutCss.ID;

                var dbItem = new DbItem(name, id) {
                    new DbField("CSS", cssAssetFieldId)
                    {
                        Value = cssValue,
                        Type = "Multi-Line Text"
                    }
                };

                _db.Add(dbItem);
                var settingsItem = _db.GetItem(dbItem.ID);

                // Act
                var result = SiteExtensions.GetAsset(settingsItem, cssAssetFieldId);

                // Assert
                Assert.NotNull(result);
                Assert.Equal(result, expected);
            }
        }

        [Fact]
        public void GetAsset_Default_JS_ReturnsAssetsStringValue()
        {
            var siteContext = SetFakeSiteContext();
            using (new SiteContextSwitcher(siteContext))
            {
                // Arrange
                var PackageVersion = "321";
                var jsValue = @"<script src=""/Assets/scripts/bundle-min.js?v={assetVersion}""></script>";
                var expected = string.Format(@"<script src=""/Assets/scripts/bundle-min.js?v={0}""></script>", PackageVersion);

                ConfigurationManager.AppSettings["PackageVersion"] = PackageVersion;

                const string name = "Setting Item";
                var id = ID.NewID;
                var jsAssetFieldId = BG.Foundation.BaseTemplates.Templates.LayoutJs.ID;

                var dbItem = new DbItem(name, id) {
                    new DbField("JS", jsAssetFieldId)
                    {
                        Value = jsValue,
                        Type = "Multi-Line Text"
                    }
                };

                _db.Add(dbItem);
                var settingsItem = _db.GetItem(dbItem.ID);

                // Act
                var result = SiteExtensions.GetAsset(settingsItem, jsAssetFieldId);

                // Assert
                Assert.NotNull(result);
                Assert.Equal(result, expected);
            }
        }

        [Fact]
        public void GetAsset_JS_ReturnsEmptyStringValue()
        {
            var siteContext = SetFakeSiteContext();
            using (new SiteContextSwitcher(siteContext))
            {
                // Arrange
                var PackageVersion = "321";
                var jsValue = "";
                var expected = string.Empty;

                ConfigurationManager.AppSettings["PackageVersion"] = PackageVersion;

                const string name = "Setting Item";
                var id = ID.NewID;
                var jsAssetFieldId = BG.Foundation.BaseTemplates.Templates.LayoutJs.ID;

                var dbItem = new DbItem(name, id) {
                    new DbField("JS", jsAssetFieldId)
                    {
                        Value = jsValue,
                        Type = "Multi-Line Text"
                    }
                };

                _db.Add(dbItem);
                var settingsItem = _db.GetItem(dbItem.ID);

                // Act
                var result = SiteExtensions.GetAsset(settingsItem, jsAssetFieldId);

                // Assert
                Assert.NotNull(result);
                Assert.Equal(result, expected);
            }
        }

        [Theory]
        [InlineData(0.4321, "£0")]
        [InlineData(0.9871, "£1")]
        [InlineData(12345.6789, "£12,346")]
        [InlineData(12345.4321, "£12,345")]
        public void FormatPrice_ReturnsPriceFormatted(decimal rawData, string formattedValue)
        {
            var siteContext = SetFakeSiteContext();
            using (new SiteContextSwitcher(siteContext))
            {
                // Arrange
                var expected = formattedValue;

                // Act
                var result = SiteExtensions.FormatPrice(rawData);

                // Assert
                Assert.NotNull(result);
                Assert.Equal(expected, result);
            }
        }

        [Theory]
        [InlineData(0, "F0", "0")]
        [InlineData(0.0, "F0", "0")]
        [InlineData(123.456, "F0", "123")]
        [InlineData(12345.6789, "E", "1.234568E+004")]
        [InlineData(null, "C", "")]
        public void FormatPrice_ReturnsNumber_DesiredFormat(double? rawData, string priceFormat, string formattedValue)
        {
            var siteContext = SetFakeSiteContext();
            using (new SiteContextSwitcher(siteContext))
            {
                // Arrange
                var expected = formattedValue;

                // Act
                var result = SiteExtensions.FormatPrice(rawData, priceFormat);

                // Assert
                Assert.NotNull(result);
                Assert.Equal(expected, result);
            }
        }

        [Theory]
        [InlineData(0, "0")]
        [InlineData(0.123456, "0")]
        [InlineData(111.111, "111")]
        [InlineData(321, "321")]
        public void FormatNumber_ReturnsRoundedNumber(decimal rawData, string formattedValue)
        {
            var siteContext = SetFakeSiteContext();
            using (new SiteContextSwitcher(siteContext))
            {
                // Arrange
                var expected = formattedValue;

                // Act
                var result = SiteExtensions.FormatNumber(rawData);

                // Assert
                Assert.NotNull(result);
                Assert.Equal(expected, result);
            }
        }

        [Theory]
        [InlineData(0, "0.00%")]
        [InlineData(0.45, "0.45%")]
        [InlineData(25.75, "25.75%")]
        [InlineData(75.00, "75.00%")]
        [InlineData(149.00, "149.00%")]
        [InlineData(0.123456, "0.12%")]
        public void FormatPercentage_ReturnsDecimalFormatted(decimal rawData, string formattedValue)
        {
            var siteContext = SetFakeSiteContext();
            using (new SiteContextSwitcher(siteContext))
            {
                // Arrange
                var expected = formattedValue;

                // Act
                var result = SiteExtensions.FormatPercentage(rawData);

                // Assert
                Assert.NotNull(result);
                Assert.Equal(expected, result);
            }
        }

        [Theory]
        [InlineData(0.4321, "£0.43")]
        [InlineData(0.9871, "£0.99")]
        [InlineData(12345.6789, "£12,345.68")]
        [InlineData(12345.4321, "£12,345.43")]
        public void FormatPrice_NoRounding_ReturnsPriceFormatted(decimal rawData, string formattedValue)
        {
            var siteContext = SetFakeSiteContext();
            using (new SiteContextSwitcher(siteContext))
            {
                // Arrange
                var expected = formattedValue;

                // Act
                var result = SiteExtensions.FormatPrice(rawData, false);

                // Assert
                Assert.NotNull(result);
                Assert.Equal(expected, result);
            }
        }

        private static void SetSettingsStructure(Db _db, string value, ID dataSourceItemId, ID templatId, ID fieldId)
        {
            var dbStructure =
                new DbItem("BGTenant", new ID())
                {
                    new DbItem("GroupWebsite", new ID())
                    {
                        new DbItem("Home", new ID())
                        {
                            new DbItem("SiteSettings", new ID())
                            {
                                new DbItem("GenericNewsSettings", new ID())
                                {
                                    new DbItem("RelatedArticlesSettings", dataSourceItemId, templatId)
                                    {
                                        new DbField("Hide Related Articles", fieldId)
                                        {
                                            Value = value,
                                            Type = "Checkbox"
                                        }
                                    }
                                }
                            }
                        }
                    }
                };

            _db.Add(dbStructure);
        }

        private static FakeSiteContext SetFakeSiteContext()
        {
            return new FakeSiteContext(new StringDictionary()
            {
                ["rootPath"] = "/sitecore/content/BGTenant/GroupWebsite",
                ["database"] = "web",
                ["name"] = "websiteName",
                ["culture"] = "en-GB",
                ["RelatedArticlesSettingsPath"] = "/Home/SiteSettings/GenericNewsSettings/RelatedArticlesSettings"
            });
        }
    }
}
