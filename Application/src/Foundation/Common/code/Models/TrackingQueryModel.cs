using System.Collections.Generic;

namespace BG.Foundation.Common.Models
{
    public class TrackingQueryModel
    {
        public TrackingQueryModel()
        {
            ParameterValues = new Dictionary<string, string>();
        }
        public Dictionary<string, string> ParameterValues { get; set; }
    }
}