using BG.Foundation.Dictionary.Helpers;
using Newtonsoft.Json;
using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.JsonResults.Models
{
    [ExcludeFromCodeCoverage]
    public class Tooltips
    {
        [JsonProperty("firstPage")]
        public string FirstPage { get; }

        [JsonProperty("prevPage")] 
        public string PrevPage { get; }

        [JsonProperty("page")] 
        public string Page { get; }

        [JsonProperty("nextPage")] 
        public string NextPage { get; }

        [JsonProperty("lastPage")] 
        public string LastPage { get; }

        public Tooltips()
        {
            FirstPage = DictionaryHelper.Dictionary("/Pagination/Tooltips/FirstPage", "First Page");
            PrevPage = DictionaryHelper.Dictionary("/Pagination/Tooltips/PreviousPage", "Previous Page");
            Page = DictionaryHelper.Dictionary("/Pagination/Tooltips/Page", "Page ");
            NextPage = DictionaryHelper.Dictionary("/Pagination/Tooltips/NextPage", "Next Page");
            LastPage = DictionaryHelper.Dictionary("/Pagination/Tooltips/LastPage", "Last Page");
        }
    }
}