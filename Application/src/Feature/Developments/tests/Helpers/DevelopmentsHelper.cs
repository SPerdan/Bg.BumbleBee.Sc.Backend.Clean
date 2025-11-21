using BG.Feature.Developments.Models;
using BG.Feature.Developments.Models.PropertiesSearch;
using BG.Foundation.BumbleBeeScSettings.Models;
using Sitecore;
using Sitecore.Collections;
using Sitecore.Data;
using Sitecore.Data.Fields;
using Sitecore.Data.Items;
using Sitecore.ExperienceForms.Processing;
using Sitecore.FakeDb;
using Sitecore.FakeDb.Sites;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace BG.Feature.Developments.Tests.Helpers
{
    public static class DevelopmentsHelper
    {
        private const string CitySectionTitleHTML = "Resources/CitySectionTitle-HTML.html";
        private const string CTAButtonViewPropertiesHTML = "Resources/CTAButton-ViewProperties-HTML.html";
        private const string PropertyTableWrapperHTML = "Resources/PropertyTable-Wrapper-HTML.html";

        private const string CommercialBlockHTML = "Resources/CommercialBlock-HTML.html";
        private const string CommercialBlockHTMLResult = "Resources/CommercialBlock-HTML-RESULT.html";

        private const string CompletedDevelopmentBlockHTML = "Resources/CompletedDevelopmentBlock-HTML.html";
        private const string CompletedDevelopmentResultBlockHTML = "Resources/CompletedDevelopmentBlock-HTML-RESULT.html";

        private const string DefaultDevelopmentBlockHTML = "Resources/DefaultDevelopmentBlock-HTML.html";

        private const string ForthcomingDevelopmentResultBlockHTML = "Resources/ForthcomingDevelopmentBlock-HTML-RESULT.html";
        private const string ReadyToMoveDevelopmentResultBlockHTML = "Resources/ReadyToMoveDevelopmentBlock-HTML-RESULT.html";

        private const string CityPageDevelopmentResultBlockHTML = "Resources/CityPageBlock-HTML-RESULT.html";
        private const string CountyPageDevelopmentResultBlockHTML = "Resources/CountyPageBlock-HTML-RESULT.html";

        #region Constants

        private const string DynamicsPropertyFolderPath =
           "/sitecore/content/BGTenant/GroupWebsite/Home/Data/DynamicsData/Properties";

        private const string DynamicsPhaseFolderPath =
            "/sitecore/content/BGTenant/GroupWebsite/Home/Data/DynamicsData/Phases";

        private const string DynamicsDevelopmentFolderPath =
            "/sitecore/content/BGTenant/GroupWebsite/Home/Data/DynamicsData/Developments";

        private const string DevelopmentPagesFolderPath =
            "/sitecore/content/BGTenant/GroupWebsite/Home/Developments";

        private const string HomePath =
            "/sitecore/content/BGTenant/GroupWebsite/Home";

        private const string LocalAreasItemFolderPath =
            "/sitecore/content/BGTenant/GroupWebsite/Home/Data/Developments/LocalArea";

        private const string LocalAreaItemFolderPath =
            "/sitecore/content/BGTenant/GroupWebsite/Home/SiteSettings/LocalAreaSettings/LocalAreas";

        private const string CategoryItemFolderPath =
            "/sitecore/content/BGTenant/GroupWebsite/Home/SiteSettings/LocalAreaSettings/Category";

        private const string SubCategoryItemFolderPath =
            "/sitecore/content/BGTenant/GroupWebsite/Home/SiteSettings/LocalAreaSettings/SubCategory";

        private const string AvailableUnitsKeyItemFolderPath =
            "/sitecore/content/BGTenant/GroupWebsite/Home/SiteSettings/AvailableUnitsSettings/Key";

        private const string AvailableUnitsTypeItemFolderPath =
            "/sitecore/content/BGTenant/GroupWebsite/Home/SiteSettings/AvailableUnitsSettings/Type";

        private const string AvailableUnitsStatusItemFolderPath =
            "/sitecore/content/BGTenant/GroupWebsite/Home/SiteSettings/AvailableUnitsSettings/Status";

        private const string AvailableUnitsOccupiersItemFolderPath =
            "/sitecore/content/BGTenant/GroupWebsite/Home/SiteSettings/AvailableUnitsSettings/Occupiers";

        private const string AvailableUnitsContainerItemFolderPath =
            "/sitecore/content/BGTenant/GroupWebsite/Home/Data/Developments/AvailableUnits";

        private const string PropertyEnergyEfficiencyBandsFolderPath =
            "/sitecore/content/BGTenant/GroupWebsite/Home/SiteSettings/Developments/PropertyEnergyEfficiencyBands";

        private const string BrandsFolderPath =
            "/sitecore/content/BGTenant/GroupWebsite/Home/SiteSettings/Brands";

        private const string PropertVirtualTourContentCardPath =
            "/sitecore/content/BGTenant/GroupWebsite/Home/Data/PageContent/VirtualTourContentCard/Properties";

        #endregion Constants

        #region Sitecore Structure

        public static void SetDefaultStructure(Db db)
        {
            var dbStructure =
                new DbItem("BGTenant", new ID())
                {
                    new DbItem("GroupWebsite", new ID())
                    {
                        new DbItem("Home", new ID())
                        {
                            new DbItem("Developments", new ID()),
                            new DbItem("CommercialUnits", new ID()),
                            new DbItem("Data", new ID())
                            {
                                new DbItem("DynamicsData")
                                {
                                    new DbItem("Developments"),
                                    new DbItem("Phases"),
                                    new DbItem("Properties")
                                },
                                new DbItem("Developments")
                                {
                                    new DbItem("LocalArea"),
                                    new DbItem("AvailableUnits")
                                },
                                new DbItem("PageContent")
                                {
                                    new DbItem("VirtualTourContentCard")
                                    {
                                        new DbItem("Properties")
                                    }
                                }
                            },
                            new DbItem("SiteSettings", new ID())
                            {
                                new DbItem("Brands"),
                                new DbItem("LocalAreaSettings")
                                {
                                    new DbItem("Category"),
                                    new DbItem("SubCategory"),
                                    new DbItem("LocalAreas")
                                },
                                new DbItem("AvailableUnitsSettings")
                                {
                                    new DbItem("Key",SitecoreItems.AvailableUnitsSettings.Key),
                                    new DbItem("Occupiers"),
                                    new DbItem("Status"),
                                    new DbItem("Type")
                                },
                                new DbItem("Developments")
                                {
                                    new DbItem("PropertyEnergyEfficiencyBands", new ID("{F7F5C8AC-808C-4911-BA91-CA0529829E1F}")),
                                }
                            }
                        }
                    }
                };

            db.Add(dbStructure);
        }

        public static void InsertItemAtPath(Db db, string path, DbItem item)
        {
            var parentItem = db.Database.GetItem(path);
            item.ParentID = parentItem.ID;
            db.Add(item);
        }

        #endregion Sitecore Structure

        #region Create DbTemplates

        public static DbTemplate CreateDynamicsPropertyTemplate(ID dynamicsBaseDevelopmentTemplateId, ID dynamicsBasePhaseTemplateId)
        {
            var propertyTemplate = new DbTemplate("Property", Templates.DynamicsData.Property.ID)
            {
                new DbField("Property Id", Templates.DynamicsData.Property.Fields.PropertyID),
                new DbField("Property Estimated Completion", Templates.DynamicsData.Property.Fields.EstimatedCompletion),
                new DbField("Property Floor", Templates.DynamicsData.Property.Fields.Floor),
                new DbField("Property No Of Bedrooms", Templates.DynamicsData.Property.Fields.NoOfBedrooms),
                new DbField("Property Number", Templates.DynamicsData.Property.Fields.Number),
                new DbField("Property Price", Templates.DynamicsData.Property.Fields.Price),
                new DbField("ReleaseToInternet", Templates.DynamicsData.Property.Fields.ReleaseToInternet),
                new DbField("Property Square Footage", Templates.DynamicsData.Property.Fields.SquareFootage),
                new DbField("Property Status", Templates.DynamicsData.Property.Fields.Status),
                new DbField("Property Type", Templates.DynamicsData.Property.Fields.Type),
                new DbField("Property Style", Templates.DynamicsData.Property.Fields.Style),
                new DbField("Show Price", Templates.DynamicsData.Property.Fields.ShowPrice),
                new DbField("Release Start Date", Templates.DynamicsData.Property.Fields.ReleaseStartDate),
                new DbField("Release End Date", Templates.DynamicsData.Property.Fields.ReleaseEndDate),
                new DbField("Energy Efficiency Rating", Templates.DynamicsData.Property.TradingStandardsFields.EnergyEfficiencyRating),
                new DbField("SiteCode", Templates.DynamicsData.Property.Fields.SiteCode),
                new DbField("PlotCode", Templates.DynamicsData.Property.Fields.PlotCode)
            };
            propertyTemplate.BaseIDs = new[] { dynamicsBaseDevelopmentTemplateId, dynamicsBasePhaseTemplateId };

            return propertyTemplate;
        }

        public static DbTemplate CreateDynamicsPhaseTemplate(ID dynamicsBaseDevelopmentTemplateId, ID dynamicsBasePhaseTemplateId)
        {
            var phaseTemplate = new DbTemplate("Phase", Templates.DynamicsData.Phase.ID)
            {
                new DbField("PhaseMarketingName", Templates.DynamicsData.Phase.Fields.PhaseMarketingName)
            };
            phaseTemplate.BaseIDs = new[] { dynamicsBaseDevelopmentTemplateId, dynamicsBasePhaseTemplateId };

            return phaseTemplate;
        }

        public static DbTemplate CreateDynamicsDevelopmentTemplate(ID dynamicsBaseDevelopmentTemplateId)
        {
            var developmentTemplate = new DbTemplate("Development", Templates.DynamicsData.Development.ID)
            {
                new DbField("DevelopmentMarketingName", Templates.DynamicsData.Development.Fields.DevelopmentMarketingName)
            };
            developmentTemplate.BaseIDs = new[] { dynamicsBaseDevelopmentTemplateId };

            return developmentTemplate;
        }

        public static DbTemplate CreateDevelopmentPageTemplate(ID basePropertiesTemplateId = default, ID baseStraplineTemplateId = default)
        {
            var developmentPageTemplate = new DbTemplate("DevelopmentPage", Templates.Pages.DevelopmentPage.ID)
            {
                new DbField("RelatedDevelopment", Templates.Pages.DevelopmentPage.Fields.RelatedDevelopment),
                new DbField("Title",  Templates.Pages.DevelopmentPage.Fields.PageTitle),
                new DbField("Latitude", Templates.Pages.DevelopmentPage.Fields.Latitude),
                new DbField("Longitude", Templates.Pages.DevelopmentPage.Fields.Longitude),
                new DbField("MarketingLatitude", Templates.Pages.DevelopmentPage.Fields.MarketingLatitude),
                new DbField("MarketingLongitude", Templates.Pages.DevelopmentPage.Fields.MarketingLongitude),
                new DbField("MarketingIcon", Templates.Pages.DevelopmentPage.Fields.MarketingIcon),
                new DbField("Icon", Templates.Pages.DevelopmentPage.Fields.Icon),
                new DbField("PhoneNumber", Templates.CallTracking.Fields.PhoneNumber),
                new DbField("CallDescription", Templates.Pages.DevelopmentPage.Fields.CallDescription),
                new DbField("FindAddress", Templates.Pages.DevelopmentPage.Fields.FindAddress),
                new DbField("Address", Templates.Pages.DevelopmentPage.Fields.Address),
                new DbField("ShortDescription", Templates.Pages.DevelopmentPage.Fields.ShortDescription),
                new DbField("PreviewImage", Templates.Pages.DevelopmentPage.Fields.PreviewImage),
                new DbField("Brand", Templates.Pages.DevelopmentPage.Fields.Brand),
                new DbField("Completed", Templates.Pages.DevelopmentPage.Fields.Completed)
            };
            var baseIds = new List<ID>();

            if (!ID.IsNullOrEmpty(basePropertiesTemplateId))
            {
                baseIds.Add(basePropertiesTemplateId);
            }

            if (!ID.IsNullOrEmpty(baseStraplineTemplateId))
            {
                baseIds.Add(baseStraplineTemplateId);
            }

            developmentPageTemplate.BaseIDs = baseIds.ToArray();

            return developmentPageTemplate;
        }

        public static DbTemplate CreatePhasePageTemplate(ID basePropertiesTemplateId = default, ID baseStraplineTemplateId = default)
        {
            var phasePageTemplate = new DbTemplate("PhasePage", Templates.Pages.PhasePage.ID)
            {
                new DbField("RelatedPhase", Templates.Pages.PhasePage.Fields.RelatedPhase)
            };

            var baseIds = new List<ID>();

            if (!ID.IsNullOrEmpty(basePropertiesTemplateId))
            {
                baseIds.Add(basePropertiesTemplateId);
            }

            if (!ID.IsNullOrEmpty(baseStraplineTemplateId))
            {
                baseIds.Add(baseStraplineTemplateId);
            }

            phasePageTemplate.BaseIDs = baseIds.ToArray();

            return phasePageTemplate;
        }

        public static DbTemplate CreatePropertyPageTemplate()
        {
            return new DbTemplate("PropertyPage", Templates.Pages.PropertyPage.ID)
            {
                new DbField("EnergyEfficiencyRatingDescription", Templates.Pages.PropertyPage.Fields.EnergyEfficiencyRatingDescription)
            };
        }

        //TODO - TO BE REMOVE
        public static DbTemplate CreateBasePropertiesTemplate()
        {
            var template = new DbTemplate("Properties")
            {
                new DbField("Properties", Templates.Pages.PhasePage.Fields.Properties)
            };

            return template;
        }

        public static DbTemplate CreateBaseStraplineTemplate()
        {
            var template = new DbTemplate("Strapline")
            {
                new DbField("Strapline", Foundation.BaseTemplates.Templates.Strapline.Fields.Title)
            };

            return template;
        }

        public static DbTemplate CreateBaseDynamicsDevelopmentTemplate()
        {
            var template = new DbTemplate("Development Id")
            {
                new DbField("Development Id", Templates.DynamicsData.Development.Fields.DevelopmentID)
            };

            return template;
        }

        public static DbTemplate CreateBaseDynamicsPhaseTemplate()
        {
            var template = new DbTemplate("Phase Id")
            {
                new DbField("Phase Id", Templates.DynamicsData.Phase.Fields.PhaseID)
            };

            return template;
        }

        public static DbTemplate CreateLocalAreaItemTemplate()
        {
            return new DbTemplate("Local Area")
            {
                new DbField("Name", Templates.LocalAreaItem.Fields.Name),
                new DbField("Address", Templates.LocalAreaItem.Fields.Address),
                new DbField("PostCode", Templates.LocalAreaItem.Fields.PostCode),
                new DbField("Longitude", Templates.LocalAreaItem.Fields.Longitude),
                new DbField("Latitude", Templates.LocalAreaItem.Fields.Latitude),
                new DbField("Category", Templates.LocalAreaItem.Fields.Category),
                new DbField("SubCategory", Templates.LocalAreaItem.Fields.SubCategory)
            };
        }

        public static DbTemplate CreateCategoryItemTemplate()
        {
            return new DbTemplate("Category")
            {
                new DbField("Title Category", Templates.Category.Fields.Text)
            };
        }

        public static DbTemplate CreateSubCategoryItemTemplate(ID baseTemplateId)
        {
            var subCategoryItemTemplate = new DbTemplate("SubCategory")
            {
                new DbField("Image", Templates.SubCategory.Fields.Image)
            };
            subCategoryItemTemplate.BaseIDs = new[] { baseTemplateId };

            return subCategoryItemTemplate;
        }

        public static DbTemplate CreateLocalAreasTemplate(ID baseTemplateId)
        {
            var localAreasTemplate = new DbTemplate("LocalArea")
            {
                new DbField("ZoomLevel", Templates.LocalAreas.Fields.ZoomLevel),
                new DbField("LocalAreas", Templates.LocalAreas.Fields.List)
            };
            localAreasTemplate.BaseIDs = new[] { baseTemplateId };

            return localAreasTemplate;
        }

        public static DbTemplate CreateBaseTitleTemplate()
        {
            return new DbTemplate("Title")
            {
                new DbField("Title", Templates.SubCategory.Fields.Text)
            };
        }

        public static DbTemplate CreateAvailableUnitsItemTemplate()
        {
            var availableUnitsItemTemplate = new DbTemplate("AvailableUnitsItem")
            {
                new DbField("Block", Templates.AvailableUnitsItem.Fields.Block),
                new DbField("Unit", Templates.AvailableUnitsItem.Fields.Unit),
                new DbField("Status", Templates.AvailableUnitsItem.Fields.Status),
                new DbField("Type", Templates.AvailableUnitsItem.Fields.Type),
                new DbField("Occupiers", Templates.AvailableUnitsItem.Fields.Occupiers),
                new DbField("Sq ft", Templates.AvailableUnitsItem.Fields.Sq_ft)
            };

            return availableUnitsItemTemplate;
        }

        public static DbTemplate CreateAvailableUnitsContainerTemplate()
        {
            return new DbTemplate("AvailableUnitsContainer");
        }

        public static DbTemplate CreateAvailableUnitsTypeItemTemplate(ID baseTemplateId)
        {
            var availableUnitsTypeItemTemplate = new DbTemplate("AvailableUnitsTypeItem")
            {
                new DbField("Key", Templates.AvailableUnitsTypeItem.Fields.Key),
            };
            availableUnitsTypeItemTemplate.BaseIDs = new[] { baseTemplateId };
            return availableUnitsTypeItemTemplate;
        }

        public static DbTemplate CreateAvailableUnitsKeyItemTemplate(ID baseTemplateId)
        {
            var keyItemTemplate = new DbTemplate("KeyItem")
            {
                new DbField("Text Color", Templates.AvailableUnitsKeyItem.Fields.Color),
            };
            keyItemTemplate.BaseIDs = new[] { baseTemplateId };

            return keyItemTemplate;
        }

        public static DbTemplate CreateAvailableUnitsOccupiersItemTemplate(ID baseTemplateId)
        {
            var occupiersItemTemplate = new DbTemplate("OccupiersItem")
            {
                new DbField("Link", Templates.AvailableUnitsOccupiersItem.Fields.Link)
            };
            occupiersItemTemplate.BaseIDs = new[] { baseTemplateId };

            return occupiersItemTemplate;
        }

        public static DbTemplate CreateAvailableUnitsStatusItemTemplate()
        {
            var statusItemTemplate = new DbTemplate("StatusItem")
            {
                new DbField("Value", Templates.AvailableUnitsStatusItem.Fields.Text)
            };

            return statusItemTemplate;
        }

        public static DbTemplate CreateCommercialUnitsTemplate()
        {
            return new DbTemplate("Commercial Units", Templates.Pages.OtherDevelopmentsProjects.ID);
        }

        public static DbTemplate CreateCommercialUnitPageItemTemplate()
        {
            return new DbTemplate("Commercial Unit Item")
            {
                new DbField("Page Title", Templates.Pages.CommercialUnitPage.Fields.PageTitle),
                new DbField("Address", Templates.Pages.CommercialUnitPage.Fields.Address),
                new DbField("Short Description", Templates.Pages.CommercialUnitPage.Fields.ShortDescription),
                new DbField("Preview Image", Templates.Pages.CommercialUnitPage.Fields.PreviewImage),
                new DbField("AvailableUnits", Templates.Pages.CommercialUnitPage.Fields.AvailableUnits)
            };
        }

        public static DbTemplate CreatePropertyEnergyEfficiencyBandTemplate()
        {
            return new DbTemplate("Property Energy Efficiency Band")
            {
                new DbField("Band", Templates.PropertyEnergyEfficiencyBand.Fields.Band),
                new DbField("InferiorLimit", Templates.PropertyEnergyEfficiencyBand.Fields.InferiorLimit),
                new DbField("Superior Limit", Templates.PropertyEnergyEfficiencyBand.Fields.SuperiorLimit),
                new DbField("Color", Templates.PropertyEnergyEfficiencyBand.Fields.Color)
            };
        }

        public static DbTemplate CreateBrandTemplate()
        {
            return new DbTemplate("Brands")
            {
                new DbField("Link", Foundation.BaseTemplates.Templates.Brand.Fields.Link),
                new DbField("Logo", Foundation.BaseTemplates.Templates.Brand.Fields.Logo),
                new DbField("Name", Foundation.BaseTemplates.Templates.Brand.Fields.Name),
            };
        }

        #endregion Create DbTemplates

        #region Get folder paths

        public static string GetDynamicsPropertyFolderPath()
        {
            return DynamicsPropertyFolderPath;
        }

        public static string GetDynamicsPhaseFolderPath()
        {
            return DynamicsPhaseFolderPath;
        }

        public static string GetDynamicsDevelopmentFolderPath()
        {
            return DynamicsDevelopmentFolderPath;
        }

        public static string GetDevelopmentPagesFolderPath()
        {
            return DevelopmentPagesFolderPath;
        }

        public static string GetHomePath()
        {
            return HomePath;
        }

        public static string GetLocalAreasItemFolderPath()
        {
            return LocalAreasItemFolderPath;
        }

        public static string GetLocalAreaItemFolderPath()
        {
            return LocalAreaItemFolderPath;
        }

        public static string GetCategoryItemFolderPath()
        {
            return CategoryItemFolderPath;
        }

        public static string GetSubCategoryItemFolderPath()
        {
            return SubCategoryItemFolderPath;
        }

        public static string GetAvailableUnitsKeyItemFolderPath()
        {
            return AvailableUnitsKeyItemFolderPath;
        }

        public static string GetAvailableUnitsTypeItemFolderPath()
        {
            return AvailableUnitsTypeItemFolderPath;
        }

        public static string GetAvailableUnitsStatusItemFolderPath()
        {
            return AvailableUnitsStatusItemFolderPath;
        }

        public static string GetAvailableUnitsOccupiersItemFolderPath()
        {
            return AvailableUnitsOccupiersItemFolderPath;
        }

        public static string GetAvailableUnitsContainerItemFolderPath()
        {
            return AvailableUnitsContainerItemFolderPath;
        }

        public static string GetPropertyEnergyEfficiencyBandsFolderPath()
        {
            return PropertyEnergyEfficiencyBandsFolderPath;
        }

        public static string GetBrandsFolderPath()
        {
            return BrandsFolderPath;
        }

        public static string GetPropertVirtualTourContentCardPath()
        {
            return PropertVirtualTourContentCardPath;
        }

        #endregion Get folder paths

        #region Create DbItems

        public static DbItem CreatePhasePage(ID templateId, string name, string title = "",
              string available = "", string relatedPhase = "", string strapline = "")
        {
            return new DbItem(name, new ID(), templateId)
            {
                new DbField(title, Templates.Pages.PhasePage.Fields.Title)
                {
                    Value = title
                },
                new DbField("Description", Templates.Pages.PhasePage.Fields.ShortDescription)
                {
                    Value = "The phase description",
                    Type = "RichText"
                },
                new DbField("Image", Templates.Pages.PhasePage.Fields.Image)
                {
                    Value = "",
                    Type = "ImageField"
                },
                new DbField("Available", Templates.Pages.PhasePage.Fields.Available)
                {
                    Value = available,
                },
                new DbField("RelatedPhase", Templates.Pages.PhasePage.Fields.RelatedPhase)
                {
                    Value = relatedPhase
                },
                new DbField("Strapline", Foundation.BaseTemplates.Templates.Strapline.Fields.Title)
                {
                    Value = strapline
                }
            };
        }

        public static DbItem CreateDevelopmentPage(ID templateId, string name, string relatedDevelopment = "", string title = "", string latitude = "", string longitude = "", string marketingLatitude = "",
            string marketingLongitude = "", string strapline = "", string phoneNumber = "", string callDescription = "", string findAddress = "",
            string address = "", string shortDescription = "", string brand = "", string previewImage = "", string completed = "")
        {
            return new DbItem(name, new ID(), templateId)
            {
               new DbField("RelatedDevelopment", Templates.Pages.DevelopmentPage.Fields.RelatedDevelopment)
                {
                    Value = relatedDevelopment
                },
               new DbField("Title",  Templates.Pages.DevelopmentPage.Fields.PageTitle)
                {
                    Value = title
                },
                new DbField("Latitude", Templates.Pages.DevelopmentPage.Fields.Latitude)
                {
                    Value = latitude
                },
                new DbField("Longitude", Templates.Pages.DevelopmentPage.Fields.Longitude)
                {
                    Value = longitude
                },
                new DbField("MarketingLatitude", Templates.Pages.DevelopmentPage.Fields.MarketingLatitude)
                {
                    Value = marketingLatitude
                },
                new DbField("MarketingLongitude", Templates.Pages.DevelopmentPage.Fields.MarketingLongitude)
                {
                    Value = marketingLongitude
                },
                new DbField("MarketingIcon", Templates.Pages.DevelopmentPage.Fields.MarketingIcon)
                {
                    Value = string.Empty
                },
                new DbField("Icon", Templates.Pages.DevelopmentPage.Fields.Icon)
                {
                    Value = string.Empty
                },
                new DbField("Strapline", Foundation.BaseTemplates.Templates.Strapline.Fields.Title)
                {
                    Value = strapline
                },
                new DbField("PhoneNumber", Templates.CallTracking.Fields.PhoneNumber)
                {
                    Value = phoneNumber
                },
                new DbField("CallDescription", Templates.Pages.DevelopmentPage.Fields.CallDescription)
                {
                    Value = callDescription
                },
                new DbField("FindAddress", Templates.Pages.DevelopmentPage.Fields.FindAddress)
                {
                    Value = findAddress
                },
                new DbField("Address", Templates.Pages.DevelopmentPage.Fields.Address)
                {
                    Value = address
                },
                new DbField("ShortDescription",Templates.Pages.DevelopmentPage.Fields.ShortDescription)
                {
                    Value = shortDescription
                },
                new DbField("Brand",Templates.Pages.DevelopmentPage.Fields.Brand)
                {
                    Value = brand
                },
                new DbField("PreviewImage",Templates.Pages.DevelopmentPage.Fields.PreviewImage)
                {
                    Value = previewImage
                },
                new DbField("Completed", Templates.Pages.DevelopmentPage.Fields.Completed)
                {
                    Value = completed
                }
            };
        }

        public static DbItem CreatePropertyPage(ID templateId, string name, string energyEfficiencyRatingDescription = "")
        {
            return new DbItem(name, new ID(), templateId)
            {
                new DbField("EnergyEfficiencyRatingDescription", Templates.Pages.PropertyPage.Fields.EnergyEfficiencyRatingDescription)
                {
                    Value = energyEfficiencyRatingDescription
                }
            };
        }

        public static DbItem CreateDynamicsDevelopmentItem(ID templateId, string name, ID developmentId, string developmentMarketingName = "")
        {
            return new DbItem(name, new ID(), templateId)
            {
                new DbField("DevelopmentId", Templates.DynamicsData.Development.Fields.DevelopmentID)
                {
                    Value = developmentId.ToString()
                },
                new DbField("Development Marketing Name",
                    Templates.DynamicsData.Development.Fields.DevelopmentMarketingName)
                {
                    Value = developmentMarketingName
                }
            };
        }

        public static DbItem CreateDynamicsPhaseItem(ID templateId, string itemName, ID developmentId, ID phaseId, string phaseMarketingName = "")
        {
            return new DbItem(itemName, new ID(), templateId)
            {
                new DbField("DevelopmentId", Templates.DynamicsData.Phase.Fields.DevelopmentID)
                {
                    Value = developmentId.ToString()
                },
                new DbField("PhaseId", Templates.DynamicsData.Phase.Fields.PhaseID)
                {
                    Value = phaseId.ToString()
                },
                new DbField("Phase Marketing Name", Templates.DynamicsData.Phase.Fields.PhaseMarketingName)
                {
                    Value = phaseMarketingName
                }
            };
        }

        public static DbItem CreateDynamicsPropertyItem(ID templateId, string name, ID developmentId = default, ID phaseId = default, ID propertyId = default,
          string releaseToInternet = "", string status = "", string price = "", string showPrice = "", string releaseStartDate = "", string releaseEndDate = "",
          string type = "", string estimatedCompletion = "", string energyEfficiencyRating = "", string siteCode = "", string plotCode = "")
        {
            return new DbItem(name, new ID(), templateId)
            {
                new DbField("Development Id", Templates.DynamicsData.Property.Fields.DevelopmentID)
                        {
                            Value = ID.IsNullOrEmpty(developmentId)?ID.NewID.ToString(): developmentId.ToString()
                        },
                        new DbField("Phase Id", Templates.DynamicsData.Property.Fields.PhaseID)
                        {
                            Value =ID.IsNullOrEmpty(phaseId)?ID.NewID.ToString(): phaseId.ToString()
                        },
                        new DbField("Property Id", Templates.DynamicsData.Property.Fields.PropertyID)
                        {
                            Value = ID.IsNullOrEmpty(propertyId)?ID.NewID.ToString(): propertyId.ToString()
                        },
                        new DbField("Property Estimated Completion", Templates.DynamicsData.Property.Fields.EstimatedCompletion)
                        {
                            Value = estimatedCompletion
                        },
                        new DbField("Property Floor", Templates.DynamicsData.Property.Fields.Floor)
                        {
                            Value = "1"
                        },
                        new DbField("Property No Of Bedrooms", Templates.DynamicsData.Property.Fields.NoOfBedrooms)
                        {
                            Value = "3"
                        },
                        new DbField("Property Number", Templates.DynamicsData.Property.Fields.Number)
                        {
                            Value = "100"
                        },
                        new DbField("Property Price", Templates.DynamicsData.Property.Fields.Price)
                        {
                            Value = price
                        },
                        new DbField("ReleaseToInternet", Templates.DynamicsData.Property.Fields.ReleaseToInternet)
                        {
                            Value = releaseToInternet
                        },
                        new DbField("Property Square Footage", Templates.DynamicsData.Property.Fields.SquareFootage)
                        {
                            Value = string.Empty
                        },
                        new DbField("Property Status", Templates.DynamicsData.Property.Fields.Status)
                        {
                            Value = status
                        },
                        new DbField("Property Type", Templates.DynamicsData.Property.Fields.Type)
                        {
                            Value = type
                        },
                        new DbField("Property Style", Templates.DynamicsData.Property.Fields.Style)
                        {
                            Value = string.Empty
                        },
                        new DbField("Show Price", Templates.DynamicsData.Property.Fields.ShowPrice)
                        {
                            Value = showPrice
                        },
                        new DbField("Release Start Date", Templates.DynamicsData.Property.Fields.ReleaseStartDate)
                        {
                            Value = releaseStartDate
                        },
                        new DbField("Release End Date", Templates.DynamicsData.Property.Fields.ReleaseEndDate)
                        {
                            Value = releaseEndDate
                        },
                        new DbField("Energy Efficiency Rating", Templates.DynamicsData.Property.TradingStandardsFields.EnergyEfficiencyRating)
                        {
                            Value = energyEfficiencyRating
                        },
                        new DbField("SiteCode", Templates.DynamicsData.Property.Fields.SiteCode)
                        {
                            Value = siteCode
                        },
                        new DbField("PlotCode", Templates.DynamicsData.Property.Fields.PlotCode)
                        {
                            Value = plotCode
                        }
            };
        }

        public static DbItem CreateLocalAreaItem(ID templateId, string localAreaItemName, string name, string address, string postCode, string latitude, string longitude,
          string category = "", string subCategory = "")
        {
            return new DbItem(localAreaItemName, new ID(), templateId)
            {
                new DbField("Name", Templates.LocalAreaItem.Fields.Name)
                {
                    Value = name
                },
                new DbField("Address", Templates.LocalAreaItem.Fields.Address)
                {
                    Value = address
                },
                new DbField("PostCode", Templates.LocalAreaItem.Fields.PostCode)
                {
                    Value = postCode
                },
                new DbField("Latitude", Templates.LocalAreaItem.Fields.Latitude)
                {
                    Value = latitude
                },
                new DbField("Longitude", Templates.LocalAreaItem.Fields.Longitude)
                {
                    Value = longitude
                },
                new DbField("Category", Templates.LocalAreaItem.Fields.Category)
                {
                    Value = category
                },
                new DbField("SubCategory", Templates.LocalAreaItem.Fields.SubCategory)
                {
                    Value = subCategory
                }
             };
        }

        public static DbItem CreateSubCategoryItem(ID templateId, string subCategoryItemName, string title)
        {
            return new DbItem(subCategoryItemName, new ID(), templateId)
            {
                new DbField("Title SubCategory", Templates.SubCategory.Fields.Text)
                {
                    Value = title
                },
                new DbField("Image", Templates.SubCategory.Fields.Image)
                {
                    Value = string.Empty,
                }
            };
        }

        public static DbItem CreateCategoryItem(ID templateId, string categoryItemName, string title)
        {
            return new DbItem(categoryItemName, new ID(), templateId)
            {
                new DbField("Title Category", Templates.Category.Fields.Text)
                {
                    Value = title
                }
            };
        }

        public static DbItem CreateLocalAreas(ID templateId, string localAreasName, string title, string localAreas)
        {
            return new DbItem(localAreasName, new ID(), templateId)
            {
                new DbField("Title LocalArea", Templates.LocalAreas.Fields.Title)
                {
                    Value = title
                },
                new DbField("ZoomLevel", Templates.LocalAreas.Fields.ZoomLevel)
                {
                    Value = "14"
                },
                new DbField("LocalAreas", Templates.LocalAreas.Fields.List)
                {
                    Value = localAreas
                }
            };
        }

        public static DbItem CreateAvailableUnitsItem(ID templateId, string availableUnitsItemName = "", string block = "", string unit = "", string status = "", string types = "", string occupiers = "", string sqFt = "")
        {
            return new DbItem(availableUnitsItemName, new ID(), templateId)
            {
                new DbField("Block", Templates.AvailableUnitsItem.Fields.Block)
                {
                    Value = block
                },
                new DbField("Unit", Templates.AvailableUnitsItem.Fields.Unit)
                {
                    Value = unit
                },
                new DbField("Status", Templates.AvailableUnitsItem.Fields.Status)
                {
                    Value = status
                },
                new DbField("Type", Templates.AvailableUnitsItem.Fields.Type)
                {
                    Value = types
                },
                new DbField("Occupiers", Templates.AvailableUnitsItem.Fields.Occupiers)
                {
                    Value = occupiers
                },
                new DbField("Sq ft", Templates.AvailableUnitsItem.Fields.Sq_ft)
                {
                    Value = sqFt
                }
            };
        }

        public static DbItem CreateAvailableUnitsContainerItem(ID templateId, string availableUnitsContainerItemName, string availableUnitsKeys = "", string availableUnitsItems = "")
        {
            return new DbItem(availableUnitsContainerItemName, new ID(), templateId);
        }

        public static DbItem CreateAvailableUnitsTypeItem(ID templateId, string availableUnitsTypeItemName, string key, string name)
        {
            return new DbItem(availableUnitsTypeItemName, new ID(), templateId)
            {
                new DbField("Key", Templates.AvailableUnitsTypeItem.Fields.Key)
                {
                    Value = key
                },
                new DbField("Text", Templates.AvailableUnitsTypeItem.Fields.Text)
                {
                    Value = name
                }
            };
        }

        public static DbItem CreateAvailableUnitsKeyItem(ID templateId, string availableUnitsKeyItemName, string name, string color)
        {
            var keyItemTemplate = new DbItem(availableUnitsKeyItemName, new ID(), templateId)
            {
                new DbField("Text", Templates.AvailableUnitsKeyItem.Fields.Text)
                {
                    Value = name
                },
                new DbField("Text Color", Templates.AvailableUnitsKeyItem.Fields.Color)
                {
                    Value = color
                },
            };

            return keyItemTemplate;
        }

        public static DbItem CreateAvailableUnitsOccupiersItem(ID templateId, string availableUnitsOccupiersItemName, string link, string name)
        {
            return new DbItem(availableUnitsOccupiersItemName, new ID(), templateId)
            {
                new DbField("Link", Templates.AvailableUnitsOccupiersItem.Fields.Link)
                {
                    Value = link
                },
                new DbField("Text", Templates.AvailableUnitsOccupiersItem.Fields.Text)
                {
                    Value = name
                },
            };
        }

        public static DbItem CreateAvailableUnitsStatusItem(ID templateId, string availableUnitsStatusItemName, string name)
        {
            return new DbItem(availableUnitsStatusItemName, new ID(), templateId)
            {
                new DbField("Value", Templates.AvailableUnitsStatusItem.Fields.Text)
                {
                    Value = name
                }
            };
        }

        public static DbItem CreateCommercialUnitsItem(ID templateId, string commercialUnitsItemName)
        {
            return new DbItem(commercialUnitsItemName, new ID(), templateId);
        }

        public static DbItem CreateCommercialUnitPageItem(ID templateId, string commercialUnitItemName, string pageTitle, string address, string shortDescription, string availableUnitsItem = "")
        {
            return new DbItem(commercialUnitItemName, new ID(), templateId)
            {
                new DbField("Page Title", Templates.Pages.CommercialUnitPage.Fields.PageTitle)
                {
                    Value = pageTitle
                },
                new DbField("Address", Templates.Pages.CommercialUnitPage.Fields.Address)
                {
                    Value = address
                },
                new DbField("Short Description", Templates.Pages.CommercialUnitPage.Fields.ShortDescription)
                {
                    Value = shortDescription
                },
                new DbField("Preview Image", Templates.Pages.CommercialUnitPage.Fields.PreviewImage)
                {
                    Value = string.Empty
                },
                new DbField("AvailableUnits Item", Templates.Pages.CommercialUnitPage.Fields.AvailableUnits)
                {
                    Value = availableUnitsItem
                },
                new DbField("Brand", Templates.Pages.CommercialUnitPage.Fields.Brand)
                {
                    Value = string.Empty
                }
            };
        }

        public static DbItem CreatePropertyEnergyEfficiencyBandItem(ID templateId, string band, string inferiorLimit, string superiorLimit, string color)
        {
            return new DbItem("EnergyEfficiencyBand", new ID(), templateId)
            {
                new DbField("Band", Templates.PropertyEnergyEfficiencyBand.Fields.Band)
                {
                    Value = band
                },
                new DbField("InferiorLimit", Templates.PropertyEnergyEfficiencyBand.Fields.InferiorLimit)
                {
                    Value = inferiorLimit
                },
                new DbField("SuperiorLimit", Templates.PropertyEnergyEfficiencyBand.Fields.SuperiorLimit)
                {
                    Value = superiorLimit
                },
                new DbField("Color", Templates.PropertyEnergyEfficiencyBand.Fields.Color)
                {
                    Value = color
                }
            };
        }

        public static DbItem CreateBandsItem(ID templateId, string link, string name)
        {
            return new DbItem("Brand", new ID(), templateId)
            {
                new DbField("Link", Foundation.BaseTemplates.Templates.Brand.Fields.Link)
                {
                    Value = link
                },
                new DbField("Name", Foundation.BaseTemplates.Templates.Brand.Fields.Name)
                {
                    Value = name
                },
                new DbField("Logo", Foundation.BaseTemplates.Templates.Brand.Fields.Logo)
                {
                    Value = string.Empty
                }
            };
        }

        #endregion Create DbItems

        ///BGTenant/GroupWebsite/Home/SiteSettings/Developments/Status

        public static void SetDevelopmentStatuses(Db _db)
        {
            _db.Add(new DbItem("BGTenant", new ID())
            {
                new DbItem("GroupWebsite", new ID())
                {
                    new DbItem("Home", new ID())
                    {
                        new DbItem("SiteSettings", new ID())
                        {
                            new DbItem("Developments", new ID())
                            {
                                new DbItem("Status", new ID())
                                {
                                    new DbItem("Available", new ID())
                                    {
                                        new DbField("Value", Templates.Status.Fields.Value)
                                        {
                                            Value = "Available"
                                        }
                                    },
                                    new DbItem("Completed", new ID())
                                    {
                                        new DbField("Value", Templates.Status.Fields.Value)
                                        {
                                            Value = "Completed"
                                        }
                                    },
                                    new DbItem("Forthcoming", new ID())
                                    {
                                        new DbField("Value", Templates.Status.Fields.Value)
                                        {
                                            Value = "Forthcoming"
                                        }
                                    },
                                    new DbItem("ReadyToMove", new ID())
                                    {
                                        new DbField("Value", Templates.Status.Fields.Value)
                                        {
                                            Value = "ReadyToMove"
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            });
        }

        public static ID SetQuickMenuSettingPath(Db db)
        {
            ID settingsItemId = new ID();
            ID referencedItemId = new ID();
            var dbItem = new DbItem("BGTenant", new ID())
            {
                new DbItem("GroupWebsite", new ID())
                {
                    new DbItem("Home", new ID())
                    {
                        new DbItem("SiteSettings", new ID())
                        {
                            new DbItem("MyHome", new ID())
                            {
                                new DbItem("QuickMenuSaveSettings", new ID())
                                {
                                    new DbItem("QuickMenuSaveSettings",settingsItemId)
                                    {
                                        new DbField("RefSaveToFavoritesUrlItem", Foundation.BaseTemplates.Templates.GroupWebsiteHomePage.Fields.RedirectAfterSave)
                                        {
                                            Value = referencedItemId.ToString()
                                        }
                                    }
                                }
                            }
                        },

                        new DbItem("ReferencedItem", referencedItemId)
                        {
                            { FieldIDs.LayoutField, SetLayout(db) }
                        }
                    }
                }
            };

            db.Add(dbItem);
            return settingsItemId;
        }

        public static DbItem SetSearchBarFilters()
        {
            var dbFilterFolder = new DbItem("Bedrooms", ID.NewID)
            {
                new DbItem("1", ID.NewID)
                {
                    new DbField("Text", Templates.SearchBarFilterSettings.Fields.SettingText)
                    {
                        Value = "1+"
                    },
                    new DbField("Value", Templates.SearchBarFilterSettings.Fields.SettingValue)
                    {
                        Value = "1"
                    },
                    new DbField("SelectedOption", Templates.SearchBarFilterSettings.Fields.SettingSelected)
                    {
                        Value = "0"
                    }
                },
                new DbItem("2", ID.NewID)
                {
                    new DbField("Text", Templates.SearchBarFilterSettings.Fields.SettingText)
                    {
                        Value = "2+"
                    },
                    new DbField("Value", Templates.SearchBarFilterSettings.Fields.SettingValue)
                    {
                        Value = "2"
                    },
                    new DbField("SelectedOption", Templates.SearchBarFilterSettings.Fields.SettingSelected)
                    {
                        Value = "1"
                    }
                }
            };

            return dbFilterFolder;
        }

        public static IEnumerable<DevelopmentBaseData> PopulateFakeResults()
        {
            return new List<DevelopmentBaseData>
            {
                new DevelopmentBaseData
                {
                    DevelopmentName = "Grand Union",
                    DevelopmentAddress = "London, HA0 1NW",
                    DevelopmentUrl = "/developments/London/Alperton/Grand-Union",
                    ImageUrl = "/testImage",
                    PriceRange = "Prices not released"
                },
                new DevelopmentBaseData
                {
                    DevelopmentName = "White City",
                    DevelopmentAddress = "London, W12 7RQ",
                    DevelopmentUrl = "/developments/London/Alperton/White-City",
                    ImageUrl = "/testImage",
                    PriceRange = "£20,000 - £400,000"
                }
            };
        }

        public static PropertyItem CreatePropertyItem(ID propertyId, string developmentId, string phaseId, string releaseToInternet,
            string propertyEstimatedCompletion, string propertyStatus, string propertyReleaseStartDate, string propertyReleaseEndDate, decimal propertyPrice,
            string propertyType, string propertyShowPrice)
        {
            return new PropertyItem
            {
                PropertyId = propertyId,
                DevelopmentId = developmentId,
                PhaseId = phaseId,
                ReleaseToInternet = releaseToInternet,
                PropertyEstimatedCompletion = propertyEstimatedCompletion,
                PropertyStatus = propertyStatus,
                PropertyReleaseStartDate = propertyReleaseStartDate,
                PropertyReleaseEndDate = propertyReleaseEndDate,
                PropertyPrice = (double)propertyPrice,
                PropertyType = propertyType,
                PropertyNoOfBedrooms = null,
                PropertyStyle = "",
                PropertyFloor = "",
                PropertyNumber = "",
                PropertyNoOfBathrooms = "",
                PropertySquareFootage = "",
                PropertyShowPrice = propertyShowPrice
            };
        }

        public static string SetLayout(Db _db, bool setRendering = false, string phKey = "Main")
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
            _db.Add(layoutItem);

            // mock layout field
            var templateLayout = $@" <r xmlns:xsd=""http://www.w3.org/2001/XMLSchema""><d id=""{deviceId}"" l=""{layoutId}"" /></r>";

            var renderingItemId = new ID();
            var renderingUniqueItemId = new ID();

            var itemDelta = $@" <r xmlns:p=""p"" xmlns:s=""s"" p:p=""1""><d id=""{deviceId}"">
                        <r uid=""{renderingUniqueItemId}"" s:id=""{renderingItemId}"" s:ph=""{phKey}"" /></d></r>";

            if (setRendering)
            {
                var dbInnerItem = new DbItem("innerItem", ID.NewID, SitecoreItems.DownloadContentCard.ID)
                {
                    new DbField("text", Foundation.BaseTemplates.Templates.Base.SingleText)
                    {
                        Value = "brochure"
                    }
                };
                _db.Add(dbInnerItem);
                var innerItem = _db.GetItem(dbInnerItem.ID);

                var dbDataSource = new DbItem("innerItem", ID.NewID, ID.NewID);
                _db.Add(dbDataSource);
                var dataSource = _db.GetItem(dbInnerItem.ID);

                var renderingItem = new RenderingItem(innerItem);

                itemDelta = $@" <r xmlns:p=""p"" xmlns:s=""s"" p:p=""1""><d id=""{deviceId}"">
                        <r uid=""{renderingUniqueItemId}"" s:ds=""{dataSource.ID}"" s:id=""{renderingItem.ID}"" s:ph=""{phKey}"" /></d></r>";
            }

            var layout = XmlDeltas.ApplyDelta(templateLayout, itemDelta);

            Context.Device = _db.GetItem(deviceId);

            return layout;
        }

        public static void SetSearchReferencedItems(Db _db, ID fieldId)
        {
            var referencedID = ID.NewID;

            var dbItem = new DbItem("BGTenant", new ID())
            {
                new DbItem("GroupWebsite", new ID())
                {
                    new DbField("DomainUrl", Foundation.BumbleBeeScSettings.Templates.Home.Fields.DomainUrlId)
                    {
                        Value = "dev.berkeley.local"
                    },
                    new DbField("RedirectUrl",fieldId)
                    {
                        Value = referencedID.ToString()
                    },
                    new DbItem("Home",new ID())
                    {
                        new DbItem("TargetPage", referencedID, ID.NewID)
                        {
                            { FieldIDs.LayoutField, SetLayout(_db) }
                        }
                    }
                }
            };
            _db.Add(dbItem);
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
                                {
                                    new DbItem("NoPropertiesMessageDevelopmentsList", new ID(), BG.Foundation.Dictionary.Templates.DictionaryEntry.ID)
                                    {
                                        new DbField("Key")
                                        {
                                            Value = "NoPropertiesMessageDevelopmentList"
                                        },
                                        new DbField("Phrase", BG.Foundation.Dictionary.Templates.DictionaryEntry.Fields.Phrase)
                                        {
                                            Value = "No properties available"
                                        }
                                    },
                                    new DbItem("DevelopmentsStatuses", new ID(), BG.Foundation.Dictionary.Templates.DictionaryFolder.ID)
                                    {
                                        new DbItem("Available", new ID(), BG.Foundation.Dictionary.Templates.DictionaryEntry.ID)
                                        {
                                            new DbField("Key")
                                            {
                                                Value = "status_available"
                                            },
                                            new DbField("Phrase", BG.Foundation.Dictionary.Templates.DictionaryEntry.Fields.Phrase)
                                            {
                                                Value = "Available"
                                            }
                                        },
                                        new DbItem("Forthcoming", new ID(), BG.Foundation.Dictionary.Templates.DictionaryEntry.ID)
                                        {
                                            new DbField("Key")
                                            {
                                                Value = "status_forthcoming"
                                            },
                                            new DbField("Phrase", BG.Foundation.Dictionary.Templates.DictionaryEntry.Fields.Phrase)
                                            {
                                                Value = "Forthcoming"
                                            }
                                        }
                                    }
                                }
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

        public static DbItem CreateCommercialUnitListingsPage(string count = "2")
        {
            var commercialUnitListingsPage = new DbItem(Constants.DevelopmentsListStatus.Commercial, new ID(Constants.TemplateIds.CommercialUnitsId), Templates.Pages.OtherDevelopmentsProjects.ID) {
                new DbField("Preload Developments Count", Templates.PreloadDevelopments.PreloadCount.Fields.PreloadDevelopmentsCountValue)
                {
                    Value = count
                }
            };

            return commercialUnitListingsPage;
        }

        public static DbItem CreateCompletedListingsPage(string count = "2")
        {
            var commercialUnitListingsPage = new DbItem(Constants.DevelopmentsListStatus.Completed, new ID(Constants.TemplateIds.CompletedId), Templates.Pages.OtherDevelopmentsProjects.ID) {
                new DbField("Preload Developments Count", Templates.PreloadDevelopments.PreloadCount.Fields.PreloadDevelopmentsCountValue)
                {
                    Value = count
                }
            };

            return commercialUnitListingsPage;
        }

        public static DbItem CreateForthcomingListingsPage(string count = "2")
        {
            var forthcomingListingsPage = new DbItem(Constants.DevelopmentsListStatus.Forthcoming, new ID(Constants.TemplateIds.ForthcomingId), Templates.Pages.OtherDevelopmentsProjects.ID) {
                new DbField("Preload Developments Count", Templates.PreloadDevelopments.PreloadCount.Fields.PreloadDevelopmentsCountValue)
                {
                    Value = count
                }
            };

            return forthcomingListingsPage;
        }

        public static DbItem CreateReadyToMoveListingsPage(string count = "2")
        {
            var readyToMoveListingsPage = new DbItem(Constants.DevelopmentsListStatus.ReadyToMove, new ID(Constants.TemplateIds.ReadyToMoveId), Templates.Pages.OtherDevelopmentsProjects.ID) {
                new DbField("Preload Developments Count", Templates.PreloadDevelopments.PreloadCount.Fields.PreloadDevelopmentsCountValue)
                {
                    Value = count
                }
            };

            return readyToMoveListingsPage;
        }

        public static DbItem CreateCityListingsPage(string count = "2")
        {
            var cityListingsPage = new DbItem("City Listing Page", new ID(), Templates.Pages.DevelopmentCityPage.ID) {
                new DbField("Preload Developments Count", Templates.PreloadDevelopments.PreloadCount.Fields.PreloadDevelopmentsCountValue)
                {
                    Value = count
                }
            };

            return cityListingsPage;
        }

        public static DbItem CreateCountyListingsPage(string count = "2")
        {
            var countyListingsPage = new DbItem("County Listing Page", new ID(), Templates.Pages.DevelopmentCountyPage.ID) {
                new DbField("Preload Developments Count", Templates.PreloadDevelopments.PreloadCount.Fields.PreloadDevelopmentsCountValue)
                {
                    Value = count
                }
            };

            return countyListingsPage;
        }

        public static IEnumerable<Developments.Models.DevelopmentsSearch.CommercialUnitItem> SetCommercialUnitsResultData()
        {
            IEnumerable<Developments.Models.DevelopmentsSearch.CommercialUnitItem> commercialItemIds = Enumerable.Empty<Developments.Models.DevelopmentsSearch.CommercialUnitItem>();

            for (int i = 1; i < 4; i++)
            {
                var innerModel = new Developments.Models.DevelopmentsSearch.CommercialUnitItem()
                {
                    CommercialUnitId = new ID("{" + i + "0000000-0000-0000-0000-000000000000}")
                };

                commercialItemIds = commercialItemIds.Append(innerModel);
            }

            return commercialItemIds;
        }

        public static IEnumerable<Developments.Models.DevelopmentsSearch.DevelopmentItem> SetDevelopmentsResultData(string status)
        {
            IEnumerable<Developments.Models.DevelopmentsSearch.DevelopmentItem> developmentItems = Enumerable.Empty<Developments.Models.DevelopmentsSearch.DevelopmentItem>();

            for (int i = 1; i < 4; i++)
            {
                var innerModel = new Developments.Models.DevelopmentsSearch.DevelopmentItem()
                {
                    DevelopmentId = new ID("{" + i + "0000000-0000-0000-0000-000000000000}"),
                    DevelopmentStatus = status,
                    DevelopmentCity = "Development City TXT",
                    DevelopmentCounty = "DevelopmentCounty TXT",
                    DynamicsDevelopmentId = "DynamicsDevelopmentId TXT",
                    DevelopmentName = "DevelopmentName TXT",
                    DevelopmentTitle = "DevelopmentTitle TXT",
                    DevelopmentAddress = "DevelopmentAddress TXT",
                    DevelopmentPhoneNumber = "DevelopmentPhoneNumber TXT",
                    DevelopmentUrl = "DevelopmentUrl TXT",
                    UpdateDate = new DateTime(2024, 06, 26),
                    HelpToBuy = false
                };

                developmentItems = developmentItems.Append(innerModel);
            }

            return developmentItems;
        }

        public static void GetHTMLTemplates(string type, Db _db)
        {
            _db.Add(
                new DbItem("CitySectionTitle-HTML", Templates.PreloadDevelopments.PreloadHTMLSections.CitySectionTitleHTML.ID)
                {
                    new DbField("Text", Templates.PreloadDevelopments.PreloadHTMLSections.CitySectionTitleHTML.Fields.htmlTemplateMarkup)
                    {
                        Value = CitySectionTitleHTMLContent()
                    }
                }
            );

            _db.Add(
                new DbItem("CTAButton-ViewProperties-HTML", Templates.PreloadDevelopments.PreloadHTMLSections.CTAButtonViewPropertiesHTML.ID)
                {
                    new DbField("Text", Templates.PreloadDevelopments.PreloadHTMLSections.CTAButtonViewPropertiesHTML.Fields.htmlTemplateMarkup)
                    {
                        Value = CTAButtonViewPropertiesHTMLContent()
                    }
                }
            );

            _db.Add(
                new DbItem("PropertyTable-Wrapper-HTML", Templates.PreloadDevelopments.PreloadHTMLSections.PropertyTableWrapperHTML.ID)
                {
                    new DbField("Text", Templates.PreloadDevelopments.PreloadHTMLSections.PropertyTableWrapperHTML.Fields.htmlTemplateMarkup)
                    {
                        Value = PropertyTableWrapperHTMLContent()
                    }
                }
            );

            switch (type)
            {
                case Constants.DevelopmentsListStatus.Commercial:
                    _db.Add(
                        new DbItem("CommercialBlock-HTML", Templates.PreloadDevelopments.PreloadHTMLSections.CommercialBlockHTML.ID)
                        {
                            new DbField("Text", Templates.PreloadDevelopments.PreloadHTMLSections.CommercialBlockHTML.Fields.htmlTemplateMarkup)
                            {
                                Value = CommercialBlockHTMLContent()
                            }
                        }
                    );
                    break;

                case Constants.DevelopmentsListStatus.Completed:
                    _db.Add(
                        new DbItem("CompletedDevelopmentBlock-HTML", Templates.PreloadDevelopments.PreloadHTMLSections.CompletedDevelopmentBlockHTML.ID)
                        {
                            new DbField("Text", Templates.PreloadDevelopments.PreloadHTMLSections.CompletedDevelopmentBlockHTML.Fields.htmlTemplateMarkup)
                            {
                                Value = CompletedDevelopmentBlockHTMLContent()
                            }
                        }
                    );
                    break;

                default:
                    _db.Add(
                        new DbItem("DefaultDevelopmentBlock-HTML", Templates.PreloadDevelopments.PreloadHTMLSections.DevelopmentBlockHTML.ID)
                        {
                            new DbField("Text", Templates.PreloadDevelopments.PreloadHTMLSections.DevelopmentBlockHTML.Fields.htmlTemplateMarkup)
                            {
                                Value = DefaultDevelopmentBlockHTMLContent()
                            }
                        }
                    );
                    break;
            }
        }

        public static string FlattenHTMLContent(string HTML)
        {
            return HTML.Replace(System.Environment.NewLine, string.Empty).Replace("\t", string.Empty).Replace(" ", string.Empty);
        }

        public static string CitySectionTitleHTMLContent()
        {
            return File.ReadAllText(CitySectionTitleHTML);
        }

        public static string CTAButtonViewPropertiesHTMLContent()
        {
            return File.ReadAllText(CTAButtonViewPropertiesHTML);
        }

        public static string PropertyTableWrapperHTMLContent()
        {
            return File.ReadAllText(PropertyTableWrapperHTML);
        }

        public static string CommercialBlockHTMLContent()
        {
            return File.ReadAllText(CommercialBlockHTML);
        }

        public static string CommercialBlockHTMLResultContent()
        {
            return File.ReadAllText(CommercialBlockHTMLResult);
        }

        public static string CompletedDevelopmentBlockHTMLContent()
        {
            return File.ReadAllText(CompletedDevelopmentBlockHTML);
        }

        public static string CompletedDevelopmentBlockHTMLResultContent()
        {
            return File.ReadAllText(CompletedDevelopmentResultBlockHTML);
        }

        public static string DefaultDevelopmentBlockHTMLContent()
        {
            return File.ReadAllText(DefaultDevelopmentBlockHTML);
        }

        public static string ForthcomingDevelopmentBlockHTMLResultContent()
        {
            return File.ReadAllText(ForthcomingDevelopmentResultBlockHTML);
        }

        public static string ReadyToMoveDevelopmentBlockHTMLResultContent()
        {
            return File.ReadAllText(ReadyToMoveDevelopmentResultBlockHTML);
        }

        public static string CityPageDevelopmentBlockHTMLResultContent()
        {
            return File.ReadAllText(CityPageDevelopmentResultBlockHTML);
        }

        public static string CountyPageDevelopmentBlockHTMLResultContent()
        {
            return File.ReadAllText(CountyPageDevelopmentResultBlockHTML);
        }

        public static Developments.Models.CommercialUnitItem CommercialDataModel()
        {
            var devData = new Developments.Models.CommercialUnitItem();

            devData.Address = "Address TXT";
            devData.CommercialUnitsTypes = "CommercialUnitsTypes TXT";
            devData.Name = "Name TXT";
            devData.ShortDescription = "ShortDescription TXT";

            devData.ViewCommercialUnitsButton = new Button();
            devData.ViewCommercialUnitsButton.Name = "ViewCommercialUnitsButton.Name TXT";
            devData.ViewCommercialUnitsButton.Url = "ViewCommercialUnitsButton.Url TXT";

            devData.PreviewImage = new Image();
            devData.PreviewImage.Path = "PreviewImage.Path TXT";
            devData.PreviewImage.Alt = "PreviewImage.Alt TXT";

            devData.Brand = new DevelopmentBrand();
            devData.Brand.Url = "Url TXT";
            devData.Brand.BrandImage = new Image();
            devData.Brand.BrandImage.Path = "Brand.BrandImage.Path TXT";
            devData.Brand.BrandImage.Alt = "Brand.BrandImage.Alt TXT";

            devData.HomeIcon = new Image();
            devData.HomeIcon.Path = "HomeIcon.Path TXT";
            devData.HomeIcon.Alt = "HomeIcon.Alt TXT";

            return devData;
        }

        public static Developments.Models.DevelopmentItem DevelopmentDataModel(string status)
        {
            var devData = new Developments.Models.DevelopmentItem();

            devData.Name = "Name TXT";
            devData.Address = "Address TXT";
            devData.Status = status;
            devData.PropertyTypes = "PropertyTypes TXT";
            devData.PriceRange = (status == Constants.DevelopmentsListStatus.Forthcoming) ? "Prices not released" : "PriceRange TXT";
            devData.ShortDescription = "ShortDescription TXT";
            devData.ViewPropertiesButtonLabel = (status == Constants.DevelopmentsListStatus.Forthcoming) ? "" : "ViewPropertiesButtonLabel TXT";

            devData.HomeIcon = new Image();
            devData.HomeIcon.Path = "HomeIcon.Path TXT";
            devData.HomeIcon.Alt = "HomeIcon.Alt TXT";

            devData.CurrencyIcon = new Image();
            devData.CurrencyIcon.Path = "CurrencyIcon.Path TXT";
            devData.CurrencyIcon.Alt = "CurrencyIcon.Alt TXT";

            devData.CallTracking = new CallTracking();
            devData.CallTracking.PhoneNumber = "CallTracking.PhoneNumber TXT";

            devData.ViewDevelopmentButton = new Button();
            devData.ViewDevelopmentButton.Name = "ViewDevelopmentButton.Name TXT";
            devData.ViewDevelopmentButton.Url = "ViewDevelopmentButton.Url TXT";

            devData.ContactUsButton = new Button();
            devData.ContactUsButton.Name = "ContactUsButton.Name TXT";
            devData.ContactUsButton.Url = "ContactUsButton.Url TXT";

            devData.PreviewImage = new Image();
            devData.PreviewImage.Path = "PreviewImage.Path TXT";
            devData.PreviewImage.Alt = "PreviewImage.Alt TXT";

            devData.Brand = new DevelopmentBrand();
            devData.Brand.Url = "Url TXT";
            devData.Brand.BrandImage = new Image();
            devData.Brand.BrandImage.Path = "Brand.BrandImage.Path TXT";
            devData.Brand.BrandImage.Alt = "Brand.BrandImage.Alt TXT";

            return devData;
        }

        public static void SetMarketingUTMValues(Db _db)
        {
            _db.Add(new DbItem("SiteSettings", ID.NewID) {
                new DbItem("Marketing", ID.NewID)
                {
                    new DbItem("EmailTrackingValues", Templates.MarketingSiteSettings.EmailTrackingFolder.Id)
                    {
                        new DbItem(
                            "PortfolioRequestConfirmationEmail",
                            Templates.MarketingSiteSettings.EmailTrackingFolder.EmailTrackingValues.PortfolioRequestConfirmationEmail,
                            Templates.MarketingSiteSettings.SettingItemEmailTracking.Id
                        )
                        {
                            new DbField("Value", Templates.MarketingSiteSettings.SettingItemEmailTracking.Fields.Value)
                            {
                                Value = "utm_source=internaldatabase|utm_medium=email|utm_campaign=019065_portfoliothankyounotiifcation"
                            },
                            new DbField("SelectedRelatedItems", Templates.MarketingSiteSettings.SettingItemEmailTracking.Fields.SelectedRelatedItems)
                            {
                                Value = Constants.SiteSettings.MarketingSiteSettings.PortfolioRequestConfirmationForm
                            }
                        },
                        new DbItem(
                            "RegisterInterestConfirmationEmail",
                            Templates.MarketingSiteSettings.EmailTrackingFolder.EmailTrackingValues.RegisterInterestConfirmationEmail,
                            Templates.MarketingSiteSettings.SettingItemEmailTracking.Id
                        )
                        {
                            new DbField("Value", Templates.MarketingSiteSettings.SettingItemEmailTracking.Fields.Value)
                            {
                                Value = "utm_source=internaldatabase|utm_medium=email|utm_campaign=019064_registerthankyounotification"
                            },
                            new DbField("SelectedRelatedItems", Templates.MarketingSiteSettings.SettingItemEmailTracking.Fields.SelectedRelatedItems)
                            {
                                Value = Constants.SiteSettings.MarketingSiteSettings.RegisterInterestConfirmationForm
                            }
                        },
                        new DbItem(
                            "SavedSearchResultsEmail",
                            Templates.MarketingSiteSettings.EmailTrackingFolder.EmailTrackingValues.SavedSearchResultsEmail,
                            Templates.MarketingSiteSettings.SettingItemEmailTracking.Id
                        )
                        {
                            new DbField("Value", Templates.MarketingSiteSettings.SettingItemEmailTracking.Fields.Value)
                            {
                                Value = "utm_source=internaldatabase|utm_medium=email|utm_campaign=019062_mhmhpnotifications|utm_content="
                            },
                            new DbField("SelectedRelatedItems", Templates.MarketingSiteSettings.SettingItemEmailTracking.Fields.SelectedRelatedItems)
                            {
                                Value = ""
                            }
                        },
                        new DbItem(
                            "StGeorgeLandingPageConfirmationEmail",
                            Templates.MarketingSiteSettings.EmailTrackingFolder.EmailTrackingValues.StGeorgeLandingPageConfirmationEmail,
                            Templates.MarketingSiteSettings.SettingItemEmailTracking.Id
                        )
                        {
                            new DbField("Value", Templates.MarketingSiteSettings.SettingItemEmailTracking.Fields.Value)
                            {
                                Value = "utm_source=internaldatabase|utm_medium=email|utm_campaign=019066_stgeorgethankyounotification"
                            },
                            new DbField("SelectedRelatedItems", Templates.MarketingSiteSettings.SettingItemEmailTracking.Fields.SelectedRelatedItems)
                            {
                                Value = Constants.SiteSettings.MarketingSiteSettings.StGeorgeLandingPageConfirmationForm
                            }
                        }
                    }
                }
            });
        }

        public static FormSubmitContext SetFormContext(string formId)
        {
            var formSubmitContext = new FormSubmitContext(ID.NewID.ToString());
            formSubmitContext.FormId = new Guid(formId);
            return formSubmitContext;
        }

        // /sitecore/content/BGTenant/GroupWebsite/Home/SiteSettings/GlobalSettings/DevelopmentsNotification/CustomBoundaries
        public static void SetCustomBoundaries(Db _db)
        {
            _db.Add(new DbItem("BGTenant", new ID())
            {
                new DbItem("GroupWebsite", new ID())
                {
                    new DbItem("Home", new ID())
                    {
                        new DbItem("SiteSettings", new ID())
                        {
                            new DbItem("GlobalSettings", new ID())
                            {
                                new DbItem("DevelopmentsNotification", new ID())
                                {
                                    new DbItem("CustomBoundaries", Templates.CustomBoundaries.ID)
                                    {
                                        new DbItem("Boundary", new ID())
                                        { 
                                            new DbField("Value", Templates.CustomBoundaries.Fields.Text)
                                            {
                                                Value = "dashed-location-name|boundarytype01"
                                            },
                                        },
                                        new DbItem("Boundary", new ID())
                                        { 
                                            new DbField("Value", Templates.CustomBoundaries.Fields.Text)
                                            {
                                                Value = "area|boundarytype02"
                                            },
                                        },
                                        new DbItem("Boundary", new ID())
                                        { 
                                            new DbField("Value", Templates.CustomBoundaries.Fields.Text)
                                            {
                                                Value = "location name|boundarytype03"
                                            },
                                        },
                                    },
                                },
                            },
                        },
                    },
                },
            });
        }
    }
}