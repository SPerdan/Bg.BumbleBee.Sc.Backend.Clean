using BG.Feature.Developments.Models;

namespace BG.Feature.Developments.Services
{
    public interface IFindCallShareService
    {
        FindCallShare PopulateFindCallShare(string developmentId);
    }
}
