using BG.Foundation.Maps.Models;
using BingMapsSDSToolkit;
using BingMapsSDSToolkit.GeodataAPI;
using Newtonsoft.Json;
using Sitecore.Diagnostics;
using Sitecore.IO;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace BG.Foundation.Maps.Utils
{
    public class BingGeodataManager : IBingGeodataManager
    {
        private IBoundaryAlgorithm _boundaryAlgorithm { get; set; }

        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public string BoundaryEntityType { get; set; }

        private static readonly string BingMapsSubscriptionKey = Sitecore.Configuration.Settings.GetSetting(Constants.BingMaps.BingMapsSubscriptionKey);

        private List<GeodataPolygon> BounderyData { get; set; }

        public BingGeodataManager(IBoundaryAlgorithm boundaryAlgorithm)
        {
            _boundaryAlgorithm = boundaryAlgorithm;
        }

        public bool SetBoundaries()
        {
            try
            {
                var boundaryLocation = new GeodataLocation(Latitude, Longitude);
                Enum.TryParse(BoundaryEntityType, out BoundaryEntityType entityType);

                var gDataManager = Task.Run(async () =>
                                                    await GeodataManager
                                                        .GetBoundary(
                                                            new GetBoundaryRequest { Coordinate = boundaryLocation, EntityType = entityType },
                                                            BingMapsSubscriptionKey
                                                        )
                                                    ).Result;

                if (gDataManager == null || !gDataManager.Any())
                {
                    return false;
                }
                BounderyData = gDataManager[0].GetPolygons();

                return true;
            }
            catch (Exception ex)
            {
                Log.Error("Error getting boundaries for location", ex, typeof(BingGeodataManager));
                return false;
            }
        }

        public bool SetBoundaries(string boundaryName)
        {
            try
            {
                var assetPath = Constants.CodeSettings.CountyJSONFIlesPath + boundaryName.ToLower() + ".json";

                if (File.Exists(FileUtil.MapPath(assetPath)))
                {
                    var customBoundaryRawData = File.ReadAllText(FileUtil.MapPath(assetPath));

                    // Parse the JSON
                    var polygonData = JsonConvert.DeserializeObject<CustomBoundaryData>(customBoundaryRawData);

                    // Convert to List<GeodataPolygon>
                    List<GeodataPolygon> polygons = new List<GeodataPolygon>();

                    // Convert coordinate pairs to GeoDataPoint
                    List<GeodataLocation> geoPoints = polygonData.Polygon
                        .Select(coord => new GeodataLocation(coord[1], coord[0])) // latitude, longitude
                        .ToList();

                    // Create GeodataPolygon
                    GeodataPolygon polygon = new GeodataPolygon
                    {
                        ExteriorRing = geoPoints
                    };

                    polygons.Add(polygon);

                    BounderyData = polygons;

                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                Log.Error("Error getting boundaries for location", ex, typeof(BingGeodataManager));
                return false;
            }
        }

        public bool IsInBoundary(double latitude, double longitude)
        {
            var entityLocationInLondon = new GeodataLocation(latitude, longitude);
            var inBoundery = false;

            foreach (var item in BounderyData)
            {
                //Here we have to check if the entity entityLocationInLondon is inside the boundery provided GeodataManager.GetBoundary(...)
                // in Javascript this is done using Microsoft.Maps.SpatialMath.Geometry.contains(polygon, pin) and same have to be migrated in C#

                inBoundery = inBoundery || _boundaryAlgorithm.IsInside(entityLocationInLondon, item.ExteriorRing);
            }

            return inBoundery;
        }
    }
}