namespace BG.Foundation.Maps.Utils
{
    public interface IBingGeodataManager
    {
        double Latitude { get; set; }

        double Longitude { get; set; }

        string BoundaryEntityType { get; set; }

        bool SetBoundaries();

        bool SetBoundaries(string boundaryName);

        bool IsInBoundary(double latitude, double longitude);
    }
}