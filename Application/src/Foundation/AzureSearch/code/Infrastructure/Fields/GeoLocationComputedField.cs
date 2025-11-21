using BG.Foundation.AzureSearch.Models.GeoLocation;
using Sitecore.ContentSearch;
using Sitecore.ContentSearch.ComputedFields;
using Sitecore.Diagnostics;
using System.Collections.Generic;

namespace BG.Foundation.AzureSearch.Infrastructure.Fields
{
    public class GeoLocationComputedField : AbstractComputedIndexField
    {
        public override object ComputeFieldValue(IIndexable indexable)
        {
            var sitecoreIndexable = indexable as SitecoreIndexableItem;

            if (sitecoreIndexable?.Item == null || sitecoreIndexable.Item.TemplateID != Templates.DevelopmentsPage.ID)
            {
                return null;
            }

            var lat = sitecoreIndexable.Item.Fields[Templates.DevelopmentsPage.Fields.Latitude].Value;
            var longitude = sitecoreIndexable.Item.Fields[Templates.DevelopmentsPage.Fields.Longitude].Value;

            if (string.IsNullOrWhiteSpace(lat) || string.IsNullOrWhiteSpace(longitude))
            {
                return null;
            }

            var geoJson = new GeoLocationModel { Type = "Point", Coordinates = new List<double>() };

            if (!double.TryParse(longitude, out var longitudeD) || !double.TryParse(lat, out var latD))
            {
                Log.Error($"Error parsing computed field geo-locations ID: {sitecoreIndexable.Item.ID.Guid.ToString()} Name: {sitecoreIndexable.Item.ID.Guid.ToString()}", this);
                return null;
            }

            geoJson.Coordinates.Add(longitudeD);
            geoJson.Coordinates.Add(latD);

            return geoJson;
        }
    }
}