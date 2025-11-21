using BG.Foundation.BumbleBeeScSettings.Models;
using Newtonsoft.Json;
using System;
using System.Diagnostics.CodeAnalysis;

namespace BG.Feature.PageContent.Models
{
    [ExcludeFromCodeCoverage]
    public class GenericNewsArticle
    {
        public string Date { get; set; }
        public Image Image{ get; set; }
        public string Title { get; set; }
        public string ShortDescription { get; set; }
        public Button Button { get; set; }

        [JsonIgnore]
        public DateTime DateTime { get; set; }
    }
}