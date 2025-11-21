using BG.Feature.Developments.Models;
using System.Collections.Generic;

namespace BG.Feature.Developments.Services
{
    public interface IHighlightsDevelopmentsService
    {
        IEnumerable<DevelopmentBaseData> GetHighlightsDevelopments();
    }
}
