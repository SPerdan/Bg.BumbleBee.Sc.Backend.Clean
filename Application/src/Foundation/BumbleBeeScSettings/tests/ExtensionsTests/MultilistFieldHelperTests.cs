using BG.Foundation.BumbleBeeScSettings.Extensions;
using BG.Foundation.Utilities.Utils;
using Sitecore.Data;
using Sitecore.Data.Fields;
using Sitecore.FakeDb;
using System;
using Xunit;

namespace BG.Foundation.BumbleBeeScSettings.Tests.ExtensionsTests
{
    public class MultilistFieldHelperTests : IDisposable
    {
        private Db _db;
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

        [Fact]
        public void GetAllowedItems_Default_ReturnsItem()
        {
            var publicItem = Templates.PageTemplatesIds.Fields.Public;
            var whitelistIp = Templates.PageTemplatesIds.Fields.WhitelistIP;
            var whiteListIpRegexRule = Templates.PageTemplatesIds.Fields.WhitelistIPRegexRule;
            var contentPage = Templates.PageTemplatesIds.ContentPageTemplateID;

            _db = new Db();
            var publicField = new DbField("publicField", publicItem)
            {
                Name = "publicField",
                Value = ""
            };

            var dbWhiteListField = new DbField("whiteListIp", whitelistIp)
            {
                Name = "whiteListIpField",
                Value = "127.0.0.1"
            };
            var dbWhiteListRegexField = new DbField("whiteListIpRegex", whiteListIpRegexRule)
            {
                Name = "whiteListIpRegexField",
                Value = @"^127\.0\.0\.1"
            };

            var dbItem = new DbItem("test", ID.NewID, contentPage)
            {
                publicField,
                dbWhiteListField,
                dbWhiteListRegexField

            };

            var dbMultiListField = new DbField("multilist", ID.NewID)
            {
                Name = "multilistfield",
                Value = dbItem.ID.ToString(),
                Type = "MultilistField"
            };

            var dbDataSourceItem = new DbItem("Multilist Item", ID.NewID)
            {
                dbMultiListField
            };

            _db.Add(dbItem);
            _db.Add(dbDataSourceItem);
            var dataSourceItem = _db.GetItem(dbDataSourceItem.ID);

            var mlField = (MultilistField)dataSourceItem.Fields["multilistfield"];
            MultilistFieldHelper.RestrictionsBasedIp = new RequestParserTests();

            var result = mlField.GetAllowedItems();

            Assert.Single(result);
        }

        [Fact]
        public void GetAllowedItems_Default_ReturnsPublicItem()
        {
            var contentPage = Templates.PageTemplatesIds.ContentPageTemplateID;

            _db = new Db();
            var publicField = new DbField("publicField", Templates.PageTemplatesIds.Fields.Public)
            {
                Name = "publicField",
                Value = "1"
            };


            var dbItem = new DbItem("test", ID.NewID, contentPage)
            {
                publicField,

            };

            var dbMultiListField = new DbField("multilist", ID.NewID)
            {
                Name = "multilistfield",
                Value = dbItem.ID.ToString(),
                Type = "MultilistField"
            };

            var dbDataSourceItem = new DbItem("Multilist Item", ID.NewID)
            {
                dbMultiListField
            };

            _db.Add(dbItem);
            _db.Add(dbDataSourceItem);
            var dataSourceItem = _db.GetItem(dbDataSourceItem.ID);

            var mlField = (MultilistField)dataSourceItem.Fields["multilistfield"];

            MultilistFieldHelper.RestrictionsBasedIp = new RequestParserTests();

            var result = mlField.GetAllowedItems();

            Assert.Single(result);
        }

        [Fact]
        public void GetAllowedItems_Default_ReturnsExternalItem()
        {
            _db = new Db();

            var dbItem = new DbItem("test", ID.NewID, Templates.PageTemplatesIds.RedirectPageTemplateID)
            {
                new DbField("publicField", Templates.PageTemplatesIds.Fields.Public)
                {
                    Name = "publicField",
                    Value = "1"
                }
            };

            var dbMultiListField = new DbField("multilist", ID.NewID)
            {
                Name = "multilistfield",
                Value = dbItem.ID.ToString(),
                Type = "MultilistField"
            };

            var dbDataSourceItem = new DbItem("Multilist Item", ID.NewID)
            {
                dbMultiListField
            };

            _db.Add(dbItem);
            _db.Add(dbDataSourceItem);
            var dataSourceItem = _db.GetItem(dbDataSourceItem.ID);

            var mlField = (MultilistField)dataSourceItem.Fields["multilistfield"];

            var result = mlField.GetAllowedItems();

            Assert.Single(result);
        }

        [Theory]
        [InlineData(@"^(127\.0\.10\.10$")]
        [InlineData("")]
        public void GetAllowedItems_RegexNotMatched_ReturnsEmptyList(string testPattern)
        {
            _db = new Db();

            var dbWhiteListRegexField = new DbField("whiteListIpRegex", Templates.PageTemplatesIds.Fields.WhitelistIPRegexRule)
            {
                Name = "whiteListIpRegexField",
                Value = testPattern
            };
            var dbItem = new DbItem("test", ID.NewID, Templates.PageTemplatesIds.ContentPageTemplateID)
            {
                dbWhiteListRegexField

            };

            var dbMultiListField = new DbField("multilist", ID.NewID)
            {
                Name = "multilistfield",
                Value = dbItem.ID.ToString(),
                Type = "MultilistField"
            };

            var dbDataSourceItem = new DbItem("Multilist Item", ID.NewID)
            {
                dbMultiListField
            };

            _db.Add(dbItem);
            _db.Add(dbDataSourceItem);
            var dataSourceItem = _db.GetItem(dbDataSourceItem.ID);

            var mlField = (MultilistField)dataSourceItem.Fields["multilistfield"];
            MultilistFieldHelper.RestrictionsBasedIp = new RequestParserTests();

            var result = mlField.GetAllowedItems();

            Assert.Empty(result);
        }
    }


    public class RequestParserTests : IRequestParser
    {
        public string GetIp()
        {
            return "127.0.0.1";
        }
    }
}