using BG.Feature.Developments.Models.DevelopmentsSearchPage;
using System.Collections.Generic;

namespace BG.Feature.Developments.Services
{
    public interface IDevelopmentsSearchPageService
    {
        IEnumerable<DevelopmentsSearchPageItem> SearchDevelopmentsSearchPageItems(IDevelopmentsSearchPageQuery query);
        string SearchDevelopmentName(string location);
    }
}
