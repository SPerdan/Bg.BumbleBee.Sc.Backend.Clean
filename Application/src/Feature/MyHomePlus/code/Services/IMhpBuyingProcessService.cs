using BG.Feature.MyHomePlus.Models;
using BG.Foundation.ExternalWebAPI.Models;

namespace BG.Feature.MyHomePlus.Services
{
    public interface IMhpBuyingProcessService
    {
        BuyingProcessModel GetBuyingProcessModel(ContactInformation contactInformation);
    }
}