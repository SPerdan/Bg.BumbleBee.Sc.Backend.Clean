using BG.Foundation.ADB2C.Models;
using BG.Foundation.BumbleBeeScSettings.Extensions;
using BG.Foundation.MailNotifications.Models;
using Sitecore.Configuration;

namespace BG.Foundation.Common.Repositories
{
    public class UserProfileRepository : IUserProfileRepository
    {
        public EmailMessage GetWelcomeEmailModelData(UserProfile userProfile)
        {
            var emailTemplatePath = Settings.GetSetting(Constants.EmailTemplate.WelcomeEmailTemplate);
            var emailMessageTemplateItem = ItemExtensions.GetItemByPath(emailTemplatePath, false);

            return new EmailMessage
            {
                Subject = emailMessageTemplateItem
                    .Fields[BaseTemplates.Templates.BaseEmailTemplate.Fields.Subject].Value,
                From = emailMessageTemplateItem
                    .Fields[BaseTemplates.Templates.BaseEmailTemplate.Fields.From].Value,
                To = userProfile.Email,
                BodyRichText = emailMessageTemplateItem
                    .Fields[BaseTemplates.Templates.BaseEmailTemplate.Fields.BodyRichText].Value,
                BodyText = emailMessageTemplateItem
                    .Fields[BaseTemplates.Templates.BaseEmailTemplate.Fields.BodyText].Value
            };
        }
    }
}