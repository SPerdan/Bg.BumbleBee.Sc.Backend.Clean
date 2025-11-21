using BG.Feature.Awards.Models;
using NSubstitute;
using Sitecore;
using Sitecore.ContentSearch.Utilities;
using Sitecore.Data;
using Sitecore.Data.Items;
using Sitecore.FakeDb;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BG.Feature.Awards.Tests.Helpers
{
    public static class AwardsHelper
    {
        public static DbItem SetAwardsFolder()
        {
            return new DbItem("Home", new ID())
            {
                new DbItem("SiteSettings", new ID(), TemplateIDs.Folder)
                {
                    new DbItem("AwardsYears", new ID(), TemplateIDs.Folder)
                    {
                        new DbItem("2020", new ID(), Templates.AwardYear.ID)
                        {
                            new DbField("Value", Templates.AwardYear.Fields.Value)
                            {
                                Value = "2020"
                            }
                        },
                        new DbItem("2019", new ID(), Templates.AwardYear.ID)
                        {
                            new DbField("Value", Templates.AwardYear.Fields.Value)
                            {
                                Value = "2019"
                            }
                        }
                    }
                }
            };
        }

        public static List<AwardYear> GetAwardsList(Item awardItems)
        {
            var items = awardItems.GetDescendantsByTemplateWithFallback(Templates.AwardYear.ID.ToString());

            return items.Select(item => new AwardYear { YearValue = item.Fields[Templates.AwardYear.Fields.Value].Value }).ToList();
        }

        public static Item SetAwardItem(Db _db)
        {
            var dbItem = new DbItem("Item", ID.NewID);

            var dbAwardItem = new DbItem("Award Item", new ID(), Templates.Award.ID)
            {
                new DbField("AwardImage", Templates.Award.Fields.AwardImage)
                {
                    Value = dbItem.ID.ToString(),
                    Type = "ImageField"
                },
                new DbField("Date", Templates.Award.Fields.AwardDate)
                {
                    Value = "20120319T220000Z",
                    Type = "DateField"
                },
                new DbField("Title", Templates.Award.Fields.AwardTitle)
                {
                    Value = "lorem ipsum"
                },
                new DbField("Short Decription", Templates.Award.Fields.AwardContentText)
                {
                    Value = "some short description in here"
                }
            };

            _db.Add(dbItem);
            _db.Add(dbAwardItem);

            return _db.GetItem(dbAwardItem.ID);
        }

        public static AwardsSearchResultItem GetAwardResultItem(Item awardItem)
        {
            var awardsSearchResultItem = Substitute.For<AwardsSearchResultItem>();
            awardsSearchResultItem.GetItem()
                .Returns(awardItem);

            awardsSearchResultItem.AwardDate = new DateTime(2012, 3, 19);
            awardsSearchResultItem.AwardId = awardItem != null ? awardItem.ID : new ID();
            awardsSearchResultItem.IsLatestVersion = true;

            return awardsSearchResultItem;
        }
    }
}
