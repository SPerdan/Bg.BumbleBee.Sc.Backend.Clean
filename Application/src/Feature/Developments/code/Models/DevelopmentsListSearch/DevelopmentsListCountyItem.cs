using System.Collections.Generic;

namespace BG.Feature.Developments.Models.DevelopmentsListSearch
{
    public class DevelopmentsListCountyItem
    {
        public DevelopmentsListCountyItem()
        {
            County = string.Empty;
            CountyUrl = string.Empty;
            Towns = new List<DevelopmentsListCityItem>();
        }
        public string County { get; set; }
        public string CountyUrl {get; set;}
        public List<DevelopmentsListCityItem> Towns { get; set; }
    }
}