using Newtonsoft.Json;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.NewsAndInsights.Models
{
    [ExcludeFromCodeCoverage]
    public class Filters
    {
        public Filters()
        {
            All = new List<NewsFilter>();
            Brands = new List<NewsFilter>();
            Developments = new List<NewsFilter>();
            Categories = new List<NewsFilter>();
            Types = new List<NewsFilter>();
        }

        //This is a special List which will contain All Brands and All News items
        public List<NewsFilter> All { get; set; }

        public List<NewsFilter> Brands { get; set; }

        public List<NewsFilter> Developments { get; set; }

        public List<NewsFilter> Categories { get; set; }

        public List<NewsFilter> Types { get; set; }

        [JsonProperty("optGroupBrands")]
        public string BrandNews { get; set; }

        [JsonProperty("optGroupDevelopments")]
        public string DevelopmentNews { get; set; }
    }
}