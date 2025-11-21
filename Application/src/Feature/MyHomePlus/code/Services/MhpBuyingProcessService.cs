using BG.Feature.MyHomePlus.Models;
using BG.Feature.MyHomePlus.Repositories;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using BG.Foundation.ExternalWebAPI.Models;
using Sitecore;
using Sitecore.Data.Fields;
using Sitecore.Data.Items;
using Sitecore.Links;
using System;
using System.Linq;

namespace BG.Feature.MyHomePlus.Services
{
    public class MhpBuyingProcessService : IMhpBuyingProcessService
    {
        private readonly IMhpRepository _repository;

        public MhpBuyingProcessService(IMhpRepository repository)
        {
            _repository = repository;
        }

        public BuyingProcessModel GetBuyingProcessModel(ContactInformation contactInformation)
        {
            var buyingProcessModel = new BuyingProcessModel();
            var dataSourceItem = ItemExtensions.GetRenderingDataSourceItem();

            if (dataSourceItem == null || dataSourceItem.TemplateID != Templates.BuyingProcess.ID)
            {
                return buyingProcessModel;
            }

            var completed = true;

            var siteCode = Context.Item[Foundation.BaseTemplates.Templates.MyHomePlusProperty.Fields.SiteCode];
            var plotCode = Context.Item[Foundation.BaseTemplates.Templates.MyHomePlusProperty.Fields.PlotCode];

            buyingProcessModel.SiteCode = siteCode;
            buyingProcessModel.PlotCode = plotCode;

            var userEmail = _repository.GetUserEmail() ?? string.Empty;
            var adminPlusData = _repository.GetOptionAndChoicesForProperty(userEmail, siteCode, plotCode);
            if (adminPlusData == null || adminPlusData.Success.Equals(false) || adminPlusData.OptionsAndChoices.Equals(false) )
            {
                buyingProcessModel.HasOptionsAndChoices = false;
            } else
            {
                buyingProcessModel.HasOptionsAndChoices = true;
            }

            var buyingProcessTabs = ItemExtensions.GetMultilistItems(dataSourceItem, Templates.BuyingProcess.Fields.Tabs);

            buyingProcessModel.Tabs = buyingProcessTabs.Where(x => x.TemplateID == Templates.BuyingProcessTab.ID)
                .Select(item => new BuyingProcessTab()
                {
                    Item = item,
                    LeftContent = item[Templates.BuyingProcessTab.Fields.LeftContent],
                    RightContent = item[Templates.BuyingProcessTab.Fields.RightContent],
                    PrimaryButtonLink = item.Fields[Templates.BuyingProcessTab.Fields.PrimaryButtonLink],
                    ContactButtonLink = GetContactLink(),
                    ContactButtonLabel = item[Templates.BuyingProcessTab.Fields.ContactButtonLabel],
                    ShowContactButton = item[Templates.BuyingProcessTab.Fields.ShowContactButton].Equals("1"),
                    PurchaseStatus = GetPurchaseStatus(item, contactInformation, ref completed)
                }).Where(x => !string.IsNullOrEmpty(x.PurchaseStatus.Status)).ToList();
            buyingProcessModel.Title = dataSourceItem[Foundation.BaseTemplates.Templates.Base.Title];
            
            return buyingProcessModel;
        }

        private string GetContactLink()
        {
            var developmentPageItem = Context.Item.Axes.GetAncestors()
                .FirstOrDefault(x => x.TemplateID == Templates.Pages.MyHomePlusDevelopmentPage.ID);

            if (developmentPageItem == null)
            {
                return string.Empty;
            }

            var contactPageItem = developmentPageItem.Children.FirstOrDefault(x => x.TemplateID == Templates.Pages.MyHomePlusMeetTheTeamPage.ID);

            return contactPageItem != null ? LinkManager.GetItemUrl(contactPageItem) : string.Empty;
        }

        private BuyingProcessPurchaseStatus GetPurchaseStatus(BaseItem item, ContactInformation contactInformation, ref bool completed)
        {
            var purchaseStatus = new BuyingProcessPurchaseStatus();
            ReferenceField purchaseItemField = item.Fields[Templates.BuyingProcessTab.Fields.PurchaseStatus];

            if (purchaseItemField?.TargetItem == null)
            {
                return new BuyingProcessPurchaseStatus();
            }

            purchaseStatus.Status = purchaseItemField.TargetItem[Templates.PurchaseStatus.Fields.Text];
            int.TryParse(purchaseItemField.TargetItem[Templates.PurchaseStatus.Fields.Value], out var purchaseStatusId);
            purchaseStatus.StatusId = purchaseStatusId;

            if (contactInformation?.UserProperties == null || !contactInformation.UserProperties.Any())
            {
                return purchaseStatus;
            }

            var currentPageSiteCode = Context.Item[Foundation.BaseTemplates.Templates.MyHomePlusProperty.Fields.SiteCode];
            var currentPagePlotCode = Context.Item[Foundation.BaseTemplates.Templates.MyHomePlusProperty.Fields.PlotCode];

            if (string.IsNullOrEmpty(currentPageSiteCode) || string.IsNullOrEmpty(currentPagePlotCode))
            {
                return purchaseStatus;
            }

            var userProperty = contactInformation.UserProperties.FirstOrDefault(x =>
                x.SiteCode.Equals(currentPageSiteCode, StringComparison.CurrentCultureIgnoreCase) &&
                x.FinancePlotNumber.Equals(currentPagePlotCode, StringComparison.CurrentCultureIgnoreCase));

            if (userProperty == null)
            {
                return purchaseStatus;
            }
            
            if (completed)
            {
                if (purchaseStatus.StatusId != userProperty.PurchaseStatus)
                {
                    purchaseStatus.Stage = BuyingProcessStage.Completed;
                }
                else
                {
                    purchaseStatus.Stage = BuyingProcessStage.Current;
                    completed = false;
                }
            }
            else
            {
                purchaseStatus.Stage = BuyingProcessStage.NotCompleted;
            }

            return purchaseStatus;
        }
    }
}