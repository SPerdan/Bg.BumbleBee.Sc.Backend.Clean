using BG.Feature.GenericPageGrid.Model;
using NSubstitute;
using Sitecore.Collections;
using Sitecore.Data;
using Sitecore.Data.Items;
using Sitecore.FakeDb;
using Sitecore.FakeDb.Sites;
using System;
using System.Collections.Generic;

namespace BG.Feature.GenericPageGrid.Tests.Helpers
{
    public static class GenericPageGridHelper
    {
        public static FakeSiteContext SetFakeContext()
        {
            return new FakeSiteContext(new StringDictionary
            {
                ["database"] = "master",
                ["rootPath"] = "/sitecore/content",
                ["dictionaryPath"] = "/sitecore/content/BGTenant/GroupWebsite/Home/Data/Dictionary"
            });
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

        public static Item SetGridItem(Db _db)
        {
            var dbItem = new DbItem("Item", ID.NewID);

            var dbGridItem = new DbItem("inspiration", new ID(), Templates.GenericPageGrid.ID)
            {
                new DbField("image", Templates.GenericPageGrid.Fields.Image)
                {
                    Value = dbItem.ID.ToString(),
                    Type = "ImageField"
                },
                new DbField("Date", ID.NewID)
                {
                    Value = "20120319T220000Z",
                    Type = "DateField"
                },
                new DbField("Title",Templates.GenericPageGrid.Fields.Title)
                {
                    Value = "lorem ipsum"
                },
                new DbField("Short Decription", Templates.GenericPageGrid.Fields.DescriptionText)
                {
                    Value = "some short description in here"
                }
            };

            _db.Add(dbItem);
            _db.Add(dbGridItem);

            return _db.GetItem(dbGridItem.ID);
        }

        public static GenericGridPageSearchResultItem GetGridResultItem(Item gridItem)
        {
            var gridSearchResultItem = Substitute.For<GenericGridPageSearchResultItem>();

            var dt = "2012-03-19T14:57:00Z";

            gridSearchResultItem.GetItem().Returns(gridItem);

            gridSearchResultItem.UpdatedDate = dt;
            gridSearchResultItem.Title = "Title";
            gridSearchResultItem.Description = "description";
            gridSearchResultItem.Url = "local/inspiration";
            gridSearchResultItem.AllTemplates = new List<string>()
            {
                Foundation.BaseTemplates.Templates.BgWebsite.Page.ID.ToString(), Foundation.BaseTemplates.Templates.BgWebsite.Page.ID.ToString()
            };
            gridSearchResultItem.Date = dt;
            return gridSearchResultItem;
        }
    }
}
