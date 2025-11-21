using BG.Feature.MyHomePlus.Models.DevelopmentsSearch;
using System.Collections.Generic;

namespace BG.Feature.MyHomePlus.Services
{
	public interface IMhpDevelopmentsSearchService
	{
        IEnumerable<DevelopmentsSearchResultItem> SearchDevelopments(IDevelopmentsSearchQuery query);
	}
}
