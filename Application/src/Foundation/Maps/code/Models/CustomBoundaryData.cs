using Newtonsoft.Json;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.Maps.Models
{
    [ExcludeFromCodeCoverage]
    public partial class CustomBoundaryData
    {
        [JsonProperty("polygon")]
        public List<List<double>> Polygon { get; set; }
    }
}