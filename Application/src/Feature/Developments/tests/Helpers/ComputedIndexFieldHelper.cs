using BG.Feature.Developments.Models.PropertiesSearch;
using Sitecore.Data;
using Sitecore.Data.Items;
using Sitecore.FakeDb;
using System.Collections.Generic;

namespace BG.Feature.Developments.Tests.Helpers
{
    public static class ComputedIndexFieldHelper
    {
        public static Item SetRelatedDevelopmentItem(Db db)
        {
            var relatedDevId = ID.NewID;

            var dbRelatedDevItem = new DbItem("RelatedDevelopment", relatedDevId, Templates.DynamicsData.Development.ID)
            {
                new DbField(Templates.DynamicsData.Development.Fields.DevelopmentID)
                {
                    Value = ID.NewID.ToString().Replace("{", string.Empty).Replace("}", string.Empty)
                }
            };

            db.Add(dbRelatedDevItem);
            return db.GetItem(relatedDevId);
        }

        public static Item SetDevelopmentItem(Db db, ID relatedDevId)
        {
            var dbDevelopmentItem = new DbItem("Development", ID.NewID, Templates.Pages.DevelopmentPage.ID)
            {
                new DbField("Related Dev", Templates.Pages.DevelopmentPage.Fields.RelatedDevelopment)
                {
                    Value = relatedDevId.ToString()
                }
            };

            db.Add(dbDevelopmentItem);

            return db.GetItem(dbDevelopmentItem.ID);
        }

        public static IEnumerable<PropertyItem> SetPropertyResults(double? minPrice, double? maxPrice, int noOfBedrooms, string propertyType, string estimatedCompletionStatus, string status = "Available")
        {
            return new List<PropertyItem>
            {
                new PropertyItem
                {
                    PropertyPrice = minPrice,
                    ReleaseToInternet = "True",
                    PropertyShowPrice = "True",
                    PropertyNoOfBedrooms = noOfBedrooms,
                    PropertyType = propertyType,
                    PropertyStatus = status,
                    PropertyEstimatedCompletionFrom = estimatedCompletionStatus
                },
                new PropertyItem
                {
                    PropertyPrice = maxPrice,
                    ReleaseToInternet = "True",
                    PropertyShowPrice = "True",
                    PropertyNoOfBedrooms = noOfBedrooms,
                    PropertyType = propertyType,
                    PropertyStatus = status,
                    PropertyEstimatedCompletionFrom = estimatedCompletionStatus
                }
            };
        }

        public static Item SetDynamicsPropertyItem(Db db, string noOfBedrooms, string price)
        {
            var dbDynamicsPropertyItem = new DbItem("Dynamics Property", ID.NewID, Templates.DynamicsData.Property.ID)
            {
                new DbField("NoOfBedrooms", Templates.DynamicsData.Property.Fields.NoOfBedrooms)
                {
                    Value = noOfBedrooms
                },
                new DbField("Price", Templates.DynamicsData.Property.Fields.Price)
                {
                    Value = price
                }
            };

            db.Add(dbDynamicsPropertyItem);

            return db.GetItem(dbDynamicsPropertyItem.ID);
        }
    }
}
