using BG.Feature.Developments.Extension;
using BG.Feature.Developments.Services;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using BG.Foundation.Dictionary.Helpers;
using BG.Foundation.Forms.Extensions;
using BG.Foundation.Forms.Models;
using BG.Foundation.Forms.Utils;
using BG.Foundation.SessionManager.Models;
using BG.Foundation.SessionManager.Repositories;
using BG.Foundation.SessionManager.Services;
using Sitecore.Data;
using Sitecore.Data.Items;
using Sitecore.Diagnostics;
using Sitecore.ExperienceForms.Models;
using Sitecore.ExperienceForms.Processing;
using Sitecore.ExperienceForms.Processing.Actions;
using System;
using System.Linq;
using System.Web.Mvc;

namespace BG.Feature.Developments.SitecoreFormsCustomAction
{
    public class OwnNewCustomSaveAction : SubmitActionBase<string>
    {
        private readonly IMediaItemExtensions _mediaItemExtensions;
        private readonly IDevelopmentsService _developmentsService;

        public OwnNewCustomSaveAction(ISubmitActionData submitActionData) : base(submitActionData)
        {
            _mediaItemExtensions = DependencyResolver.Current.GetService<IMediaItemExtensions>();
            _developmentsService = DependencyResolver.Current.GetService<IDevelopmentsService>();
        }

        protected override bool Execute(string data, FormSubmitContext formSubmitContext)
        {
            Assert.ArgumentNotNull(formSubmitContext, nameof(formSubmitContext));
            try
            {
                var checkboxList = SitecoreFormsExtension.GetFormFieldValue(Constants.OwnNew.Form.FieldNames.CheckboxList, formSubmitContext);

                var ifaContactsFolder = ItemExtensions.GetItemByPath(Sitecore.Configuration.Settings.GetSetting(Constants.OwnNew.Settings.IfaContactsPath));
                var ifaEmailTemplate = ItemExtensions.GetItemByPath(Sitecore.Configuration.Settings.GetSetting(Constants.OwnNew.Settings.Ifa));
                var userEmailTemplate = ItemExtensions.GetItemByPath(Sitecore.Configuration.Settings.GetSetting(Constants.OwnNew.Settings.User));

                if (checkboxList != null && ifaContactsFolder != null && ifaContactsFolder.HasChildren)
                {
                    var ifaContacts = ifaContactsFolder.Children;
                    foreach (var checkbox in checkboxList.Replace(" ", string.Empty).Split(','))
                    {
                        if (ID.TryParse(checkbox, out var id))
                        {
                            var ifaContact = ifaContacts.FirstOrDefault(f => f.ID.Equals(id));
                            if (ifaContact != null)
                            {
                                SendIfaEmail(ifaContact, ifaEmailTemplate, formSubmitContext);
                            }
                        }
                    }
                }

                if (userEmailTemplate != null)
                {
                    SendUserEmail(userEmailTemplate, formSubmitContext);
                }
            }
            catch (Exception ex)
            {
                Log.Error($"[OwnNewMortgage Action] Error: ", ex, this);
                formSubmitContext.Abort();
                return false;
            }

            return true;
        }

        private bool SendIfaEmail(Item ifaContact, Item emailTemplate, FormSubmitContext formSubmitContext)
        {
            var emailAddress = ifaContact[Templates.IfaContact.Fields.Email];

            if (!string.IsNullOrWhiteSpace(emailAddress))
            {
                var emailUtil = GetEmailUtilInstance();
                var sendMailActionData = new SendMailActionData()
                {
                    ReferenceId = new Guid(emailTemplate.ID.ToString())
                };
                var name = ifaContact[Templates.IfaContact.Fields.Label];

                emailUtil.AddReplacement(Constants.OwnNew.Tokens.Ifa.IFAName, name);

                if (_developmentsService != null)
                {
                    var marketingTrackingValue = _developmentsService.GetMarketingTrackingData(Templates.MarketingSiteSettings.EmailTrackingFolder.EmailTrackingValues.OwnNewIFAConfirmationEmail);

                    emailUtil.AddReplacement(Constants.OwnNew.Tokens.MarketingTrackingTokenStatic, $"?{marketingTrackingValue}");
                    emailUtil.AddReplacement(Constants.OwnNew.Tokens.MarketingTrackingTokenDynamic, $"&{marketingTrackingValue}");

                }

                var CurrentPageUrl = SitecoreFormsExtension.GetFormFieldValue(Constants.OwnNew.Form.FieldNames.CurrentPageURL, formSubmitContext);
                emailUtil.AddReplacement(Constants.OwnNew.Tokens.Ifa.DevelopmentURL, GetLink(CurrentPageUrl));

                return emailUtil.SendEmail(sendMailActionData, formSubmitContext, emailAddress);
            }

            return false;
        }

        private bool SendUserEmail(Item emailTemplate, FormSubmitContext formSubmitContext)
        {
            var sendMailActionData = new SendMailActionData()
            {
                ReferenceId = new Guid(emailTemplate.ID.ToString())
            };

            var emailUtil = GetEmailUtilInstance();
            var starRatingImg = _mediaItemExtensions.GetImageUrl(emailTemplate, Templates.OwnNew.EmailTemplate.UserEmail.StarRatingImg);
            var ratingText = emailTemplate[Templates.OwnNew.EmailTemplate.UserEmail.RatingText];

            if (_developmentsService != null)
            {
                var marketingTrackingValue = _developmentsService.GetMarketingTrackingData(formSubmitContext);
                if (!string.IsNullOrWhiteSpace(marketingTrackingValue))
                {
                    emailUtil.AddReplacement(Constants.OwnNew.Tokens.MarketingTrackingTokenStatic, $"?{marketingTrackingValue}");
                    emailUtil.AddReplacement(Constants.OwnNew.Tokens.MarketingTrackingTokenDynamic, $"&{marketingTrackingValue}");
                }
            }

            emailUtil.AddReplacement(Constants.OwnNew.Tokens.User.HomeViews.StarRatingImg, starRatingImg);
            emailUtil.AddReplacement(Constants.OwnNew.Tokens.User.HomeViews.RatingText, ratingText);
            emailUtil.AddReplacement(Constants.OwnNew.Tokens.SignInLink, GetLink(emailTemplate, Templates.OwnNew.EmailTemplate.UserEmail.SignInLink));

            var ClientEmail = SitecoreFormsExtension.GetFormFieldValue(Constants.OwnNew.Form.FieldNames.ClientEmail, formSubmitContext);

            return emailUtil.SendEmail(sendMailActionData, formSubmitContext, ClientEmail);
        }

        private EmailUtil GetEmailUtilInstance()
        {
            var emailUtil = new EmailUtil();

            emailUtil.AddReplacement(Constants.OwnNew.Tokens.DevelopmentNameForThankYouMessage, DevelopmentItemHelper.GetDevelopmentMarketingName());

            return emailUtil;
        }

        protected override bool TryParse(string value, out string target)
        {
            target = string.Empty;

            return true;
        }

        private string GetLink(Item item, ID id)
        {
            if (item != null && !string.IsNullOrEmpty(item.LinkFieldUrl(id)))
            {
                return GetLink(item.LinkFieldUrl(id));
            }

            return string.Empty;
        }

        private string GetLink(string link)
        {
            var domain = Sitecore.Web.WebUtil.GetFullUrl(string.Empty);

            if (domain != null)
            {
                return $"{domain}{link}";
            }

            return string.Empty;
        }
    }
}