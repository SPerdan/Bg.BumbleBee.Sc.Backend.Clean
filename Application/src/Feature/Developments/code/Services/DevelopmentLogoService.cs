using BG.Feature.Developments.Models;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using Sitecore.Data;

namespace BG.Feature.Developments.Services
{
    public class DevelopmentLogoService : IDevelopmentLogoService
    {
        public DevelopmentLogo GetLogo(string developmentId)
        {
            var contextItem = Sitecore.Context.Item;
            DevelopmentLogo model = new DevelopmentLogo();

            if (contextItem != null)
            {
                if (contextItem.TemplateID.Equals(Templates.Pages.DevelopmentPage.ID)
                    || contextItem.TemplateID.Equals(Templates.Pages.CommercialUnitPage.ID))
                {
                    SetModelForDevelopmentOrCommercialUnitPage(contextItem, model);                   
                }
                else if (contextItem.TemplateID.Equals(Templates.Pages.PhasePage.ID))
                {
                    SetModelForPhasePage(contextItem, model);
                }
                else if (!string.IsNullOrEmpty(developmentId) && ShortID.TryParse(developmentId, out var developmentShortId))
                {
                    SetModelForDevelopmentId(model, developmentShortId);
                }
            }
            return model;
        }

        private void SetModelForPhasePage(Sitecore.Data.Items.Item contextItem, DevelopmentLogo model)
        {
            var hasPhaseLogo = !string.IsNullOrEmpty(contextItem.Fields[Templates.DevelopmentLogo.Fields.DevelopmentLogo].Value);
            model.CurrentItem = hasPhaseLogo ? contextItem : contextItem.Parent;
            model.IsEditable = hasPhaseLogo;
            model.Image = hasPhaseLogo ? contextItem.Fields[Templates.DevelopmentLogo.Fields.DevelopmentLogo].Value : contextItem.Parent.Fields[Templates.DevelopmentLogo.Fields.DevelopmentLogo].Value;
            model.LinkTitle = hasPhaseLogo ? contextItem.Fields[Templates.DevelopmentLogo.Fields.PageTitle].Value : contextItem.Parent.Fields[Templates.DevelopmentLogo.Fields.PageTitle].Value;
            model.Link = hasPhaseLogo ? contextItem.Url() : contextItem.Parent.Url();
        }

        private void SetModelForDevelopmentId(DevelopmentLogo model, ShortID developmentShortId)
        {
            var db = Sitecore.Context.Database;
            var developmentItem = db.GetItem(new ID(developmentShortId.ToString()));
            if (developmentItem != null)
            {
                model.CurrentItem = developmentItem;
                model.IsEditable = false;
                model.Image = developmentItem.Fields[Templates.DevelopmentLogo.Fields.DevelopmentLogo].Value;
                model.LinkTitle = developmentItem.Fields[Templates.DevelopmentLogo.Fields.PageTitle].Value;
                model.Link = developmentItem.Url();
            }
        }

        private void SetModelForDevelopmentOrCommercialUnitPage(Sitecore.Data.Items.Item contextItem, DevelopmentLogo model)
        {
            model.CurrentItem = contextItem;
            model.IsEditable = true;
            if (contextItem.Fields[Templates.DevelopmentLogo.Fields.DevelopmentLogo] != null)
            {
                model.Image = contextItem.Fields[Templates.DevelopmentLogo.Fields.DevelopmentLogo].Value;
            }
        }
    }
}