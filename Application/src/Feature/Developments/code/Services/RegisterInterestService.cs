using BG.Feature.Developments.Models;
using BG.Feature.Developments.Repositories;
using Sitecore.Data;
using System.Linq;

namespace BG.Feature.Developments.Services
{
    public class RegisterInterestService : IRegisterInterestService
    {
        private readonly IDevelopmentsRepository _developmentsRepository;

        public RegisterInterestService(IDevelopmentsRepository developmentsRepository)
        {
            _developmentsRepository = developmentsRepository;
        }

        public RegisterInterest GetRegisterInterestForm(string developmentId, string propertyId)
        {
            var registerInterest = new RegisterInterest();

            if (Sitecore.Context.Item.TemplateID == Templates.Pages.PhasePage.ID)
            {
                registerInterest = GetDevelopmentRegisterInterest(Sitecore.Context.Item.ParentID);
            }

            else if (Sitecore.Context.Item.TemplateID == Templates.Pages.PropertyPage.ID)
            {
                if (!ShortID.TryParse(developmentId, out var developmentPageShortId))
                {
                    return registerInterest;
                }

                registerInterest = GetDevelopmentRegisterInterest(new ID(developmentPageShortId.ToString()));
            }

            return registerInterest;
        }

        private RegisterInterest GetDevelopmentRegisterInterest(ID developmentPageId)
        {
            var registerInterest = new RegisterInterest();

            var developmentPage = _developmentsRepository.GetItem(developmentPageId);
            if (developmentPage == null || developmentPage.TemplateID != Templates.Pages.DevelopmentPage.ID)
            {
                return registerInterest;
            }

            var registerInterestContainer = _developmentsRepository.GetItemRendering(developmentPage,
                SitecoreItems.Renderings.RegisterInterestContainerID);
            if (registerInterestContainer == null)
            {
                return registerInterest;
            }

            registerInterest.ContainerDataSource =
                _developmentsRepository.GetItem(new ID(registerInterestContainer.Settings.DataSource));
            var registerInterestForm = _developmentsRepository
                .GetItemRenderingsByPlaceholder(developmentPage, Constants.PlaceholderKeys.DevelopmentsForm).FirstOrDefault();
            registerInterest.FormDataSourceId = registerInterestForm?.Settings.DataSource;
            registerInterest.FormRenderingId = registerInterestForm?.RenderingID.ToString();

            return registerInterest;
        }
    }
}