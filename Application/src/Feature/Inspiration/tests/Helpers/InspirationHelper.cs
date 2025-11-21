using BG.Feature.Inspiration.Models;
using Sitecore.Collections;
using Sitecore.ContentSearch.Linq;
using Sitecore.ContentSearch.Utilities;
using Sitecore.Data;
using Sitecore.FakeDb;
using Sitecore.FakeDb.Sites;
using System;
using System.Collections.Generic;

namespace BG.Feature.Inspiration.Tests.Helpers
{
    public static class InspirationHelper
    {
        public static DbItem SetAllFilters()
        {
            var dbItem = new DbItem("Inspiration", new ID())
            {
                new DbItem("AllFilters", new ID())
                {
                    new DbItem("AllCategories", new ID(), Templates.InspirationFiltersAll.ID)
                    {
                        new DbField("Text", Templates.CommonFields.Fields.Text)
                        {
                            Value = "All Categories"
                        },
                        new DbField("FilterValue", Templates.InspirationFiltersAll.Fields.FilterValue)
                        {
                            Value = "2"
                        }
                    },
                    new DbItem("AllDevelopments", new ID(), Templates.InspirationFiltersAll.ID)
                    {
                        new DbField("Text", Templates.CommonFields.Fields.Text)
                        {
                            Value = "All Developments"
                        },
                        new DbField("FilterValue", Templates.InspirationFiltersAll.Fields.FilterValue)
                        {
                            Value = "1"
                        }
                    }
                }
            };

            return dbItem;
        }

        public static void SetCategoryGroups(Db _db, string catName, ID itemId)
        {
            var dbItem1 = new DbItem("Category One", itemId)
            {
                new DbField("Text")
                {
                    Value = "Category Value One"
                }
            };
            var dbItem2 = new DbItem("Category Two", new ID())
            {
                new DbField("Text")
                {
                    Value = "Category Value Two"
                }
            };

            _db.Add(dbItem1);
            _db.Add(dbItem2);

            var categories = $"{dbItem1.ID}|{dbItem2.ID}";

            var dbItem = new DbItem("Inspiration", new ID())
            {
                new DbItem("CategoryGroups", new ID())
                {
                    new DbItem("CategoryGroupOne", new ID(), Templates.InspirationsFilterGroup.ID)
                    {
                        new DbField("Text", Templates.CommonFields.Fields.Text)
                        {
                            Value = catName
                        },
                        new DbField("Categories", Templates.InspirationsFilterGroup.Fields.Categories)
                        {
                            Value = categories,
                            Type = "MultilistField"
                        }
                    }
                }
            };

            _db.Add(dbItem);
        }

        public static void SetDevelopmentFilters(Db _db)
        {
            var dbItem = new DbItem("Inspiration", new ID())
            {
                new DbItem("Developments", new ID())
                {
                    new DbItem("DevelopmentOne", new ID())
                    {
                        new DbField("Text", Templates.CommonFields.Fields.Text)
                        {
                            Value = "Development One"
                        },
                        new DbField("Development", Templates.DevelopmentsInspirationFilter.Fields.Development)
                        {
                            Value = "{00000000-0000-0000-0000-000000000001}"
                        }
                    },
                    new DbItem("DevelopmentTwo", new ID())
                    {
                        new DbField("Text", Templates.CommonFields.Fields.Text)
                        {
                            Value = "Development Two"
                        },
                        new DbField("Development", Templates.DevelopmentsInspirationFilter.Fields.Development)
                        {
                            Value = "{00000000-0000-0000-0000-000000000002}"
                        }
                    }
                }
            };

            _db.Add(dbItem);
        }

        public static void SetFilters(Db _db, ID dbItemId)
        {
            var dbItem = new DbItem("FilterOne", dbItemId)
            {
                new DbField("Text", Templates.CommonFields.Fields.Text)
                {
                    Value = "Filter One Value"
                }
            };

            _db.Add(dbItem);
        }

        public static void SetInspirationItem(Db _db, ID dbItemId)
        {
            var dbImageItem = new DbItem("Item", new ID());

            var dbItem = new DbItem("InspirationItem", dbItemId, Templates.InspirationArticle.ID)
            {
                new DbField("Page Title", Templates.CommonFields.Fields.PageTitle)
                {
                    Value = "An Inspiration Article Item - Page Title"
                },
                new DbField("Short Description", Templates.CommonFields.Fields.ShortDescription)
                {
                    Value = "An Inspiration Article Item - Short Description"
                },
                new DbField("Image", Templates.CommonFields.Fields.SingleImage)
                {
                    Value = dbImageItem.ID.ToString(),
                    Type = "ImageField"
                },
                new DbField("Link", Templates.CommonFields.Fields.Link)
                {
                    Value = ""
                },
            };

            _db.Add(dbImageItem);
            _db.Add(dbItem);
        }

        public static void SetJSONIDSchemaItem(Db _db, ID itemId, int invalidateEntryState = 0)
        {
            var titleToken = "{{pageTitle}}";
            var dyanamicSchemaType = BG.Foundation.BaseTemplates.Templates.SearchEngineOptimizationData.Fields.DyanamicSchemaType;
            var boilePlateSchemaId = BG.Foundation.BaseTemplates.Templates.SearchEngineOptimizationData.Fields.BoilePlateSchema;

            switch (invalidateEntryState)
            {
                // Invalidate dyanamicSchemaType
                case 1:
                    dyanamicSchemaType = new ID();
                    break;
                // Invalidate boilePlateSchemaId
                case 2:
                    boilePlateSchemaId = new ID();
                    break;
            }

            var dynamicSchemaItem = new DbItem("dynamicSchemaItem", new ID())
            {
                new DbField("DyanamicSchemaType", boilePlateSchemaId)
                {
                    Value = $"<script type=\"application/ld+json\">Title: {titleToken}</script>"
                }
            };

            var dbItem = new DbItem("InspirationArticle", itemId, Templates.InspirationArticle.ID)
            {
                new DbField("DyanamicSchemaType", dyanamicSchemaType)
                {
                    Value = dynamicSchemaItem.ID.ToString()
                },
                new DbField("PageTitle", Templates.CommonFields.Fields.PageTitle)
                {
                    Value = "JSONID Page Title"
                }
            };

            _db.Add(dynamicSchemaItem);
            _db.Add(dbItem);
        }


        public static IEnumerable<InspirationSearchResultItem> GetItems(ID developmentId, ID categoryId)
        {
            return new List<InspirationSearchResultItem>
            {
                new InspirationSearchResultItem
                {
                    AllTemplates = new List<string>
                    {
                        IdHelper.NormalizeGuid(Templates.InspirationArticle.ID)
                    },
                    Language = "en",
                    TemplateId = Templates.InspirationArticle.ID,
                    IsLatestVersion = true,
                    InspirationArticleId = new ID(),
                    PageTitle = "An Inspiration Item",
                    InspirationTitle = "An Inspiration Item",
                    InspirationDescription = "Inspiration Description Content",
                    HasInspirationCategories = true,
                    HasInspirationDevelopments = true,
                    InspirationDevelopments = new List<ID> { developmentId },
                    InspirationCategories = new List<ID> { categoryId },
                    InspirationImageDetails = string.Empty,
                    UpdatedDate = DateTime.Now
                }
            };
        }

        public static FacetResults SetFacets(ID developmentId, ID categoryId)
        {
            return new FacetResults
            {
                Categories =
                {
                    new FacetCategory(Constants.FilterCategories.InspirationDevelopments,
                        new List<FacetValue>
                        {
                            new FacetValue(developmentId.ToString(), 3)
                        }),
                    new FacetCategory(Constants.FilterCategories.InspirationCategories,
                        new List<FacetValue>
                        {
                            new FacetValue(categoryId.ToString(), 5)
                        })
                }
            };
        }

        public static void SetDictionaryStructure(Db _db)
        {
            var dbStructure = new DbItem("BGTenant", new ID())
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

        public static void SetGlobalSiteLogoStructure(Db _db)
        {
            var dbImageItem = new DbItem("Item", new ID());

            var dbStructure = new DbItem("Home", new ID())
            {
                new DbItem("SiteSettings", new ID())
                {
                    new DbItem("GlobalSettings", new ID())
                    {
                        new DbItem("SiteLogo", new ID())
                        {
                            new DbItem("SiteLogo", new ID())
                            {
                                new DbField("Image", Templates.CommonFields.Fields.SingleImage)
                                {
                                    Value = dbImageItem.ID.ToString(),
                                    Type = "ImageField"
                                }
                            }
                        }
                    }
                }
            };

            _db.Add(dbImageItem);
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
    }
}