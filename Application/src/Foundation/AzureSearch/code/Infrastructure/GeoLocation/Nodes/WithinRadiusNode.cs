using Sitecore.ContentSearch.Linq.Nodes;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.AzureSearch.Infrastructure.Geolocation.Nodes
{
    [ExcludeFromCodeCoverage]
    public class WithinRadiusNode : QueryNode
    {
        public float Boost { get; protected set; }
        public string Field { get; protected set; }
        public object FieldName { get; protected set; }
        public object Latitude { get; protected set; }
        public object Longitude { get; protected set; }
        public object Radius { get; protected set; }

        public object MaxResults { get; protected set; }
        public object DistanceSort { get; protected set; }

        public QueryNode SourceNode
        {
            get;
            protected set;
        }


        public override QueryNodeType NodeType => QueryNodeType.Custom;

        public override IEnumerable<QueryNode> SubNodes => new List<QueryNode>();

        public WithinRadiusNode(object lat, object lng, object name, object withinRadiusInMiles, object distanceSort, object max)
            : this(lat, lng, name, withinRadiusInMiles, 1f, distanceSort, max)
        {

        }

        public WithinRadiusNode(object lat, object lng, object name, object withinRadiusInMiles, float boost, object distanceSort, object maxResults)
        {
            Latitude = lat;
            Longitude = lng;
            Radius = withinRadiusInMiles;
            MaxResults = maxResults;
            Boost = boost;
            DistanceSort = distanceSort;
            FieldName = name;
        }
    }
}