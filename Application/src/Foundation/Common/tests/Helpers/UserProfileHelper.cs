using Sitecore.FakeDb;

namespace BG.Foundation.Common.Tests.Helpers
{
    public static class UserProfileHelper
    {
        public static DbItem SetDefaultStructure(string subject = "", string from = "", string bodyRichText = "", string bodyText = "")
        {
            return new DbItem("WelcomeEmailTemplates")
                    {
                        new DbItem("WelcomeEmailTemplate", BaseTemplates.Templates.BaseEmailTemplate.ID)
                        {
                            new DbField("Subject", BaseTemplates.Templates.BaseEmailTemplate.Fields.Subject)
                            {
                                Value = subject
                            },
                            new DbField("From", BaseTemplates.Templates.BaseEmailTemplate.Fields.From)
                            {
                                Value = from
                            },
                            new DbField("BodyRichText", BaseTemplates.Templates.BaseEmailTemplate.Fields.BodyRichText)
                            {
                                Value = bodyRichText
                            },
                            new DbField("BodyText", BaseTemplates.Templates.BaseEmailTemplate.Fields.BodyText)
                            {
                                Value = bodyText
                            }
                        }
                    };
        }
    }
}
