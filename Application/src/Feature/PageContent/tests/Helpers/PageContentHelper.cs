using BG.Feature.PageContent.Models;
using BG.Foundation.BumbleBeeScSettings.Models;
using Sitecore;
using Sitecore.Collections;
using Sitecore.Data;
using Sitecore.FakeDb;
using Sitecore.FakeDb.Sites;
using System.Collections.Generic;
using System.Linq;

namespace BG.Feature.PageContent.Tests.Helpers
{
    public static class PageContentHelper
    {
        private static class ValueTypes
        {
            public static readonly string SingleLineText = "single-line text";
            public static readonly string Droplink = "Droplink";
            public static readonly string Treelist = "Treelist";
            public static readonly string MultilistField = "MultilistField";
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

        public static FakeSiteContext SetFakeContext()
        {
            return new FakeSiteContext(new StringDictionary()
            {
                ["rootPath"] = "/sitecore/content",
                ["database"] = "master",
                ["dictionaryPath"] = "/sitecore/content/BGTenant/GroupWebsite/Home/Data/Dictionary"
            });
        }

        #region 
        // TravelTimelineCardsServiceTests Supporting Functions

        public static DbItem BuildDummyMeasureData(Db _db)
        {
            var DummyTravelDistanceItem = new DbItem("miles", ID.NewID)
            {
                new DbField("Text", Templates.TravelTimelineCard.Fields.Text)
                {
                    Value = "miles"
                }
            };
            _db.Add(DummyTravelDistanceItem);

            return DummyTravelDistanceItem;
        }

        public static DbItem BuildDummyIconTypeData(Db _db)
        {
            var FolderId = ID.NewID;
            var ImageId = ID.NewID;

            var FolderItem = new DbItem("ImageFolder", FolderId, TemplateIDs.Folder)
            {
                new DbItem("SubImageFolder", new ID(), TemplateIDs.Folder)
                {
                    new DbItem("Images", new ID(), TemplateIDs.Folder)
                    {
                        new DbItem("Dummy Image", ImageId)
                        {
                            new DbField("Alt")
                            {
                                Value = $"Image alternative text"
                            }
                        }
                    }
                }
            };

            FolderItem.ParentID = ItemIDs.MediaLibraryRoot;
            _db.Add(FolderItem);

            var IconType = new DbItem("Travel Icon", ID.NewID)
            {
                new DbField("Image", Foundation.BaseTemplates.Templates.Base.SingleImage)
                {
                        Value = $"<image mediaid=\"{ImageId}\" />"
                }
            };
            _db.Add(IconType);

            return IconType;
        }

        public static DbItem BuildDummyTravelTimePeriodData(Db _db)
        {
            var DummyPeriodItem = new DbItem("mins", ID.NewID)
            {
                new DbField("Text", Templates.TravelTimelineCard.Fields.Text)
                {
                    Value = "mins"
                }
            };
            _db.Add(DummyPeriodItem);

            return DummyPeriodItem;
        }

        public static IEnumerable<DbItem> BuildDummyCardTypeTimeData(Db _db)
        {
            var ReturnDummyItems = new List<DbItem>();

            var DummyImage = BuildDummyIconTypeData(_db);
            var DummyPeriod = BuildDummyTravelTimePeriodData(_db);

            var TTTP1 = new DbItem("TravelTypeTimePeriod1", ID.NewID, Templates.TravelTypeTimePeriod.ID)
            {
                new DbField("IconType", Templates.TravelTypeTimePeriod.Fields.IconType)
                {
                        Value = DummyImage.ID.ToString(),
                        Type = ValueTypes.Droplink
                },
                new DbField("Time", Templates.TravelTypeTimePeriod.Fields.Time)
                {
                        Value = "10",
                        Type = ValueTypes.SingleLineText
                },
                new DbField("Period", Templates.TravelTypeTimePeriod.Fields.Period)
                {
                        Value = DummyPeriod.ID.ToString(),
                        Type = ValueTypes.Droplink
                }
            };
            _db.Add(TTTP1);
            ReturnDummyItems.Add(TTTP1);

            var TTTP2 = new DbItem("TravelTypeTimePeriod2", ID.NewID, Templates.TravelTypeTimePeriod.ID)
            {
                new DbField("IconType", Templates.TravelTypeTimePeriod.Fields.IconType)
                {
                        Value = DummyImage.ID.ToString(),
                        Type = ValueTypes.Droplink
                },
                new DbField("Time", Templates.TravelTypeTimePeriod.Fields.Time)
                {
                        Value = "20",
                        Type = ValueTypes.SingleLineText
                },
                new DbField("Period", Templates.TravelTypeTimePeriod.Fields.Period)
                {
                        Value = DummyPeriod.ID.ToString(),
                        Type = ValueTypes.Droplink
                }
            };
            _db.Add(TTTP2);
            ReturnDummyItems.Add(TTTP2);

            var TTTP3 = new DbItem("TravelTypeTimePeriod3", ID.NewID, Templates.TravelTypeTimePeriod.ID)
            {
                new DbField("IconType", Templates.TravelTypeTimePeriod.Fields.IconType)
                {
                        Value = DummyImage.ID.ToString(),
                        Type = ValueTypes.Droplink
                },
                new DbField("Time", Templates.TravelTypeTimePeriod.Fields.Time)
                {
                        Value = "30",
                        Type = ValueTypes.SingleLineText
                },
                new DbField("Period", Templates.TravelTypeTimePeriod.Fields.Period)
                {
                        Value = DummyPeriod.ID.ToString(),
                        Type = ValueTypes.Droplink
                }
            };
            _db.Add(TTTP3);
            ReturnDummyItems.Add(TTTP3);

            return ReturnDummyItems;
        }

        public static DbItem BuildDummySimpleContentCardsList(Db db)
        {
            var simpleContentCard = "SimpleContentCard";
            var simpleContentCard1 = GetTestSimpleContentCard($"{simpleContentCard}1");
            var simpleContentCard2 = GetTestSimpleContentCard($"{simpleContentCard}2");

            db.Add(simpleContentCard1);
            db.Add(simpleContentCard2);

            var simpleContentCards = $"{simpleContentCard1.ID}|{simpleContentCard2.ID}";

            var dbMultiListField = new DbField(Templates.SimpleContentCardList.Fields.SimpleContentCards)
            {
                Value = simpleContentCards,
                Type = ValueTypes.MultilistField
            };

            var dbDataSourceItem = new DbItem("Item", ID.NewID)
            {
                dbMultiListField
            };

            db.Add(dbDataSourceItem);
            return dbDataSourceItem;
        }

        public static DbItem BuildDummyTravelTimelineCardStruct(Db _db, bool ThemeColour = true)
        {
            var DummyMeasureData = BuildDummyMeasureData(_db);
            var DummyCardTypeTimeData = BuildDummyCardTypeTimeData(_db);
            var DummyCardTypeTimeDataIDs = DummyCardTypeTimeData.Select(x => x.ID.ToString()).ToArray();

            var returnObj = new DbItem("TravelTimelineFolder", ID.NewID, Templates.TravelTimelineCardsFolder.ID)
            {
                Fields =
                {
                    new DbField("Primary Color", Templates.TravelTimelineCardsFolder.Fields.TravelTimelineThemeColour)
                    {
                            Value = ThemeColour ? "000000" : "",
                            Type = ValueTypes.SingleLineText
                    },
                },
                Children =
                {
                    new DbItem("TravelTimelineCard1", ID.NewID, Templates.TravelTimelineCard.ID)
                    {
                        new DbField("Landmark Title", Templates.TravelTimelineCard.Fields.LandmarkTitle)
                        {
                                Value = "Test Example 01",
                                Type = ValueTypes.SingleLineText
                        },
                        new DbField("Distance", Templates.TravelTimelineCard.Fields.Distance)
                        {
                                Value = "10",
                                Type = ValueTypes.SingleLineText
                        },
                        new DbField("Measure", Templates.TravelTimelineCard.Fields.Measure)
                        {
                                Value = DummyMeasureData.ID.ToString(),
                                Type = ValueTypes.Droplink
                        },
                        new DbField("List of Travel Methods and Times", Templates.TravelTimelineCard.Fields.ListTravelTypesMethodsTimes)
                        {
                                Value = $"{DummyCardTypeTimeDataIDs[0]}",
                                Type = ValueTypes.Treelist
                        }
                    },
                    new DbItem("TravelTimelineCard2", ID.NewID, Templates.TravelTimelineCard.ID)
                    {
                        new DbField("Landmark Title", Templates.TravelTimelineCard.Fields.LandmarkTitle)
                        {
                                Value = "Test Example 02",
                                Type = ValueTypes.SingleLineText
                        },
                        new DbField("Distance", Templates.TravelTimelineCard.Fields.Distance)
                        {
                                Value = "20",
                                Type = ValueTypes.SingleLineText
                        },
                        new DbField("Measure", Templates.TravelTimelineCard.Fields.Measure)
                        {
                                Value = DummyMeasureData.ID.ToString(),
                                Type = ValueTypes.Droplink
                        },
                        new DbField("List of Travel Methods and Times", Templates.TravelTimelineCard.Fields.ListTravelTypesMethodsTimes)
                        {
                                Value = $"{DummyCardTypeTimeDataIDs[0]}|{DummyCardTypeTimeDataIDs[1]}",
                                Type = ValueTypes.Treelist
                        }
                    },
                    new DbItem("TravelTimelineCard3", ID.NewID, Templates.TravelTimelineCard.ID)
                    {
                        new DbField("Landmark Title", Templates.TravelTimelineCard.Fields.LandmarkTitle)
                        {
                                Value = "Test Example 03",
                                Type = ValueTypes.SingleLineText
                        },
                        new DbField("Distance", Templates.TravelTimelineCard.Fields.Distance)
                        {
                                Value = "30",
                                Type = ValueTypes.SingleLineText
                        },
                        new DbField("Measure", Templates.TravelTimelineCard.Fields.Measure)
                        {
                                Value = DummyMeasureData.ID.ToString(),
                                Type = ValueTypes.Droplink
                        },
                        new DbField("List of Travel Methods and Times", Templates.TravelTimelineCard.Fields.ListTravelTypesMethodsTimes)
                        {
                                Value = $"{DummyCardTypeTimeDataIDs[0]}|{DummyCardTypeTimeDataIDs[1]}|{DummyCardTypeTimeDataIDs[2]}",
                                Type = ValueTypes.Treelist
                        }
                    }
                }
            };
            _db.Add(returnObj);

            return returnObj;
        }

        public static DbItem BuildDummyTravelTimelineCardStruct(Db _db, int distance, bool ThemeColour = true)
        {
            var travelTimelines = new DbItem("TravelTimelineFolder", ID.NewID, Templates.TravelTimelineCardsFolder.ID)
            {
                Fields =
                {
                    new DbField("Primary Color", Templates.TravelTimelineCardsFolder.Fields.TravelTimelineThemeColour)
                    {
                        Value = ThemeColour ? "000000" : "",
                        Type = "single-line text"
                    },
                },
                Children =
                {
                    new DbItem("TravelTimelineCard1", ID.NewID, Templates.TravelTimelineCard.ID)
                    {
                        new DbField("Landmark Title", Templates.TravelTimelineCard.Fields.LandmarkTitle)
                        {
                            Value = "Test Example 01",
                            Type = "single-line text"
                        },
                        new DbField("Distance", Templates.TravelTimelineCard.Fields.Distance)
                        {
                            Value = distance.ToString(),
                            Type = "single-line text"
                        },
                    }
                }
            };

            _db.Add(travelTimelines);

            var travelDistancesMile = new DbItem("Travel Distances (Mile)", Templates.TravelTimelineData.TravelDistances.Fields.Mile)
            {
                Fields = {
                    new DbField("Text", Templates.TravelTimelineCard.Fields.Text)
                    {
                        Value = "mile",
                        Type = "single-line text"
                    },
                }
            };

            var travelDistancesMiles = new DbItem("Travel Distances (Miles)", Templates.TravelTimelineData.TravelDistances.Fields.Miles)
            {
                Fields = {
                    new DbField("Text", Templates.TravelTimelineCard.Fields.Text)
                    {
                        Value = "miles",
                        Type = "single-line text"
                    },
                }
            };

            _db.Add(travelDistancesMile);
            _db.Add(travelDistancesMiles);

            return travelTimelines;
        }

        public static IEnumerable<TravelTimelineCard> PopulateTravelTimelineCards(bool SubItems = true)
        {
            var TravelTimelineCards = new List<TravelTimelineCard>();

            for (int i = 1; i < 4; i++)
            {
                var TravelTimelineCard = new TravelTimelineCard
                {
                    LandmarkTitle = "Test Example 0" + i,
                    Distance = (i * 10).ToString(),
                    Measure = "miles",
                    ListTravelMethodsTimes = SubItems ? PopulateTravelTimelineSubCardElements(i) : new List<TravelTypeTimePeriod>()
                };

                TravelTimelineCards.Add(TravelTimelineCard);
            }

            return TravelTimelineCards;
        }

        public static IEnumerable<TravelTypeTimePeriod> PopulateTravelTimelineSubCardElements(int count)
        {
            var CardSubItems = new List<TravelTypeTimePeriod>();

            for (int i = 1; i < count + 1; i++)
            {
                var CardTypeTimeSubItem = new TravelTypeTimePeriod
                {
                    IconUrl = "domain/image/url/path",
                    IconAlt = "Image alternative text",
                    Time = (i * 10).ToString(),
                    Period = "mins"
                };

                CardSubItems.Add(CardTypeTimeSubItem);
            }

            return CardSubItems;
        }

        public static Image GetDummyImageData()
        {
            var mediaModel = new Image();
            mediaModel.Alt = "Image alternative text";
            mediaModel.Path = "domain/image/url/path";
            return mediaModel;
        }

        #endregion

        #region Private Static Methods

        private static DbItem GetTestSimpleContentCard(string name)
        {
            var title = "Title";
            var text = "Text";

            return new DbItem(name, ID.NewID, Templates.SimpleContentCard.ID)
            {
                Fields = {
                    new DbField(title, Templates.SimpleContentCard.Fields.Title)
                    {
                        Value = $"{name} {title}",
                        Type = ValueTypes.SingleLineText
                    },
                    new DbField(text, Templates.SimpleContentCard.Fields.Text)
                    {
                        Value = $"{name} {text}",
                        Type = ValueTypes.SingleLineText
                    }
                }
            };
        }

        #endregion
    }
}
