using System.Collections.Generic;

namespace BG.Feature.Developments.Models.DevelopmentsListSearch
{
    public class DevelopmentsListSearchResultsItem
    {
        public DevelopmentsListSearchResultsItem()
        {
            Counties = new List<DevelopmentsListCountyItem>();
        }
        public List<DevelopmentsListCountyItem> Counties { get; set; }
    }
}