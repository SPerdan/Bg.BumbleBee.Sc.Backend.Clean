using System;
using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.AzureSearch.Models.GeoLocation
{
    [ExcludeFromCodeCoverage]
    public class LocationCoordinates
    {
        private double _latitude;
        private double _longitude;

        public LocationCoordinates(double latitude, double longitude)
        {
            Latitude = latitude;
            Longitude = longitude;
        }

        [SuppressMessage("Major Code Smell", "S3928:Parameter names used into ArgumentException constructors should match an existing one ", Justification = "<Pending>")]
        public double Latitude
        {
            get => _latitude;
            set
            {
                if (value < -90.0 || value > 90.0)
                {
                    throw new ArgumentOutOfRangeException(nameof(Latitude), value, "Value must be between -90 and 90 inclusive.");
                }

                if (double.IsNaN(value))
                {
                    throw new ArgumentException("Latitude must be a valid number.", nameof(Latitude));
                }

                _latitude = value;
            }
        }

        [SuppressMessage("Major Code Smell", "S3928:Parameter names used into ArgumentException constructors should match an existing one ", Justification = "<Pending>")]
        public double Longitude
        {
            get => _longitude;
            set
            {
                if (value < -180.0 || value > 180.0)
                {
                    throw new ArgumentOutOfRangeException(nameof(Longitude), value, "Value must be between -180 and 180 inclusive.");
                }

                if (double.IsNaN(value))
                {
                    throw new ArgumentException("Longitude must be a valid number.", nameof(Longitude));
                }

                _longitude = value;
            }
        }
    }
}