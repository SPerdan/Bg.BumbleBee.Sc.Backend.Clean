using BingMapsSDSToolkit;
using System;
using System.Collections.Generic;

namespace BG.Foundation.Maps.Utils
{
    public class BoundaryAlgorithm1 : IBoundaryAlgorithm
    {
        static readonly int INF = 10000;

        // Returns true if the point p lies 
        // inside the polygon[] with n vertices 
        public bool IsInside(GeodataLocation p, IEnumerable<GeodataLocation> polygon)
        {
            var polygons = polygon as List<GeodataLocation>;
            // There must be at least 3 vertices in polygon[] 
            if (polygons.Count < 3)
            {
                return false;
            }

            // Create a point for line segment from p to infinite 
            GeodataLocation extreme = new GeodataLocation(INF, p.Longitude);

            // Count intersections of the above line 
            // with sides of polygon 
            int count = 0, i = 0;
            do
            {
                int next = (i + 1) % polygons.Count;

                // Check if the line segment from 'p' to 
                // 'extreme' intersects with the line 
                // segment from 'polygon[i]' to 'polygon[next]' 
                if (DoIntersect(polygons[i],
                                polygons[next], p, extreme))
                {
                    // If the point 'p' is colinear with line 
                    // segment 'i-next', then check if it lies 
                    // on segment. If it lies, return true, otherwise false 
                    if (Orientation(polygons[i], p, polygons[next]) == 0)
                    {
                        return OnSegment(polygons[i], p,
                                        polygons[next]);
                    }
                    count++;
                }
                i = next;
            } while (i != 0);

            // Return true if count is odd, false otherwise 
            return count % 2 == 1; // Same as (count%2 == 1) 
        }

        private static bool OnSegment(GeodataLocation p, GeodataLocation q, GeodataLocation r)
        {
            if (q.Latitude <= Math.Max(p.Latitude, r.Latitude) &&
                q.Latitude >= Math.Min(p.Latitude, r.Latitude) &&
                q.Longitude <= Math.Max(p.Longitude, r.Longitude) &&
                q.Longitude >= Math.Min(p.Longitude, r.Longitude))
            {
                return true;
            }
            return false;
        }

        // To find orientation of ordered triplet (p, q, r). 
        // The function returns following values 
        // 0 --> p, q and r are colinear 
        // 1 --> Clockwise 
        // 2 --> Counterclockwise 
        private static int Orientation(GeodataLocation p, GeodataLocation q, GeodataLocation r)
        {
            var val = (q.Longitude - p.Longitude) * (r.Latitude - q.Latitude) -
                    (q.Latitude - p.Latitude) * (r.Longitude - q.Longitude);

            if (val == 0)
            {
                return 0; // colinear 
            }
            return val > 0 ? 1 : 2; // clock or counterclock wise 
        }

        // The function that returns true if 
        // line segment 'p1q1' and 'p2q2' intersect. 
        private static bool DoIntersect(GeodataLocation p1, GeodataLocation q1,
                                GeodataLocation p2, GeodataLocation q2)
        {
            // Find the four orientations needed for 
            // general and special cases 
            int o1 = Orientation(p1, q1, p2);
            int o2 = Orientation(p1, q1, q2);
            int o3 = Orientation(p2, q2, p1);
            int o4 = Orientation(p2, q2, q1);

            // General case 
            if (o1 != o2 && o3 != o4)
            {
                return true;
            }

            // Special Cases 
            // p1, q1 and p2 are colinear and 
            // p2 lies on segment p1q1 
            if (o1 == 0 && OnSegment(p1, p2, q1))
            {
                return true;
            }

            // p1, q1 and p2 are colinear and 
            // q2 lies on segment p1q1 
            if (o2 == 0 && OnSegment(p1, q2, q1))
            {
                return true;
            }

            // p2, q2 and p1 are colinear and 
            // p1 lies on segment p2q2 
            if (o3 == 0 && OnSegment(p2, p1, q2))
            {
                return true;
            }

            // p2, q2 and q1 are colinear and 
            // q1 lies on segment p2q2 
            if (o4 == 0 && OnSegment(p2, q1, q2))
            {
                return true;
            }

            // Doesn't fall in any of the above cases 
            return false;
        }
    }
}
