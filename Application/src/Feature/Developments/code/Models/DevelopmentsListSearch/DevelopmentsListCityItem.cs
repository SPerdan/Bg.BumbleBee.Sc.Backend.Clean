using System.Collections.Generic;

namespace BG.Feature.Developments.Models.DevelopmentsListSearch
{
    public class DevelopmentsListCityItem
    {
        public DevelopmentsListCityItem()
        {
            DevelopmentIds = new List<string>();
        }
        public string Title { get; set; }
        public string CityUrl { get; set; } = string.Empty;
        public List<string> DevelopmentIds { get; set; }
    }
}