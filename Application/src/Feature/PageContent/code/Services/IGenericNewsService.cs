

using BG.Feature.PageContent.Models;
using System.Collections.Generic;

namespace BG.Feature.PageContent.Services
{
    public interface IGenericNewsService
    {
        GenericNews GetGenericNews(string filterTag, int noOfItemsPerPage);
        IEnumerable<string> GetGenericNewsTags();
    }
}
