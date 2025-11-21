using BG.Foundation.JsonResults.Models;
using Newtonsoft.Json;
using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.Common.Models
{
    [ExcludeFromCodeCoverage]
    public class PaginationModel
    {
        [JsonProperty("totalNoOfItems")]
        public int TotalNoOfItems { get; set; }

        [JsonProperty("selectedPage")]
        public int SelectedPage { get; set; }

        [JsonProperty("noOfItemsPerPage")]
        public int NoOfItemsPerPage { get; set; }

        [JsonProperty("tooltips")]
        public Tooltips Tooltips { get; }

        public PaginationModel()
        {
            Tooltips = new Tooltips();
        }
    }
}