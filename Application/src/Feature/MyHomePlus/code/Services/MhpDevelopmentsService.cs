using BG.Feature.MyHomePlus.Models.Developments;
using BG.Feature.MyHomePlus.Repositories;
using BG.Foundation.BumbleBeeScSettings.Models.Development;
using BG.Foundation.Common.Services;
using Sitecore.Data;
using Sitecore.Data.Items;

namespace BG.Feature.MyHomePlus.Services
{
    public class MhpDevelopmentsService : IMhpDevelopmentsService
    {
        private readonly IMhpRepository _mhpRepository;
        private readonly IMhpDevelopmentService _mhpDevelopmentService;

        public MhpDevelopmentsService(IMhpRepository mhpRepository, IMhpDevelopmentService mhpDevelopmentService)
        {
            _mhpRepository = mhpRepository;
            _mhpDevelopmentService = mhpDevelopmentService;
        }

        public DevelopmentItem GetDevelopmentById(string developmentId)
        {
            if (string.IsNullOrWhiteSpace(developmentId))
            {
                return new DevelopmentItem();
            }

            var developmentPageItem = _mhpRepository.GetItem(new ID(developmentId));

            if (developmentPageItem == null || developmentPageItem.TemplateID != Templates.Pages.MyHomePlusDevelopmentPage.ID)
            {
                return new DevelopmentItem();
            }

            return _mhpRepository.PopulateDevelopmentItem(developmentPageItem);
        }

        public DevelopmentTheme GetDevelopmentTheme(Item item, string siteCode = "")
        {
            var developmentTheme = new DevelopmentTheme();

            if (!string.IsNullOrWhiteSpace(siteCode))
            {
                developmentTheme = GetThemeBySiteCodeAndPlotCode(siteCode);
            }
            else
            {
                while (item.TemplateID != Foundation.BaseTemplates.Templates.LayoutTheme.TemplateId)
                {
                    if (item.TemplateID != Foundation.BaseTemplates.Templates.MyHomePlusPages.MyHomePlusDevelopmentPage)
                    {
                        item = item.Parent;
                        continue;
                    }

                    developmentTheme = _mhpRepository.GetDevelopmentTheme(item);

                    if (!string.IsNullOrWhiteSpace(developmentTheme.PrimaryColor) ||
                        !string.IsNullOrWhiteSpace(developmentTheme.SecondaryColor) ||
                        !string.IsNullOrWhiteSpace(developmentTheme.TertiaryColor))
                    {
                        return developmentTheme;
                    }

                    item = item.Parent;
                }
            }

            return developmentTheme;
        }

        public DevelopmentLogo GetLogo(Item item, ID imageFieldId)
        {
            var logo = new DevelopmentLogo();
            while (item.TemplateID != Foundation.BaseTemplates.Templates.MyHomePlusPages.MyHomePlusDevelopmentPage
                   && item.TemplateID != Foundation.BaseTemplates.Templates.LayoutTheme.TemplateId)
            {
                item = item.Parent;
            }

            if (item.TemplateID != Foundation.BaseTemplates.Templates.LayoutTheme.TemplateId)
            {
                logo = _mhpRepository.GetLogo(item, imageFieldId);
            }
            return logo;
        }

        private DevelopmentTheme GetThemeBySiteCodeAndPlotCode(string siteCode)
        {
            var propertyItem = _mhpDevelopmentService.GetProperty(siteCode);
            var developmentItem = propertyItem != null ? _mhpDevelopmentService.GetDevelopment(propertyItem) : null;
            return developmentItem != null ? _mhpRepository.GetDevelopmentTheme(developmentItem) : new DevelopmentTheme();
        }
    }
}