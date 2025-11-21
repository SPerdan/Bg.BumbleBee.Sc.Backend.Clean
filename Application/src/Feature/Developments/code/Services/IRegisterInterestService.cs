using BG.Feature.Developments.Models;

namespace BG.Feature.Developments.Services
{
    public interface IRegisterInterestService
    {
        RegisterInterest GetRegisterInterestForm(string developmentId, string propertyId);
    }
}