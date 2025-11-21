using BG.Foundation.BumbleBeeScSettings.Extensions;
using BG.Foundation.MailNotifications.Models;
using Sitecore;
using Sitecore.Data;
using Sitecore.Data.Fields;
using Sitecore.Diagnostics;
using Sitecore.Globalization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using log4net;

namespace BG.Foundation.MailNotifications.Helpers
{
    public static class SendMailHelper
    {
        public static EmailLoggingControlModel GetEmailLoggingControlModel()
        {
            var emailAddress = string.Empty;
            var log = false;
            var item = ItemExtensions.GetItemById(new ID(Constants.EmailLoggingControlId));
            if (item != null)
            {
                emailAddress = item[Templates.EmailLoggingControl.Fields.EmailAddress];
                CheckboxField checkboxField = item.Fields[Templates.EmailLoggingControl.Fields.Log];
                log = checkboxField.Checked;
            }
            return new EmailLoggingControlModel() { Log = log, EmailAddress = emailAddress };
        }

        public static bool SendEmail(string emailSubject, string emailFrom, string emailTo, string emailContent, string emailContentText, bool isBodyHtml, string emailBCC = "", bool addHeader = false, bool log = false)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(emailTo) && string.IsNullOrWhiteSpace(emailFrom))
                {
                    return false;
                }

                var fromAddress = new MailAddress(emailFrom);
                var emailMessage = new MailMessage()
                {
                    Subject = emailSubject,
                    From = fromAddress,
                    IsBodyHtml = isBodyHtml,
                    Body = isBodyHtml ? emailContent : emailContentText
                };

                if (addHeader && !string.IsNullOrWhiteSpace(fromAddress.Host))
                {
                    var header = $"<{Guid.NewGuid()}@{fromAddress.Host}>";
                    emailMessage.Headers.Add("Message-ID", header);
                }

                FillMailAddressCollection(SplitEmails(emailTo), emailMessage.To);
                FillMailAddressCollection(SplitEmails(emailBCC), emailMessage.Bcc);

                MainUtil.SendMail(emailMessage);

                var emailLoggingControlModel = GetEmailLoggingControlModel();

                if (emailLoggingControlModel != null && (emailLoggingControlModel.Log || log))
                {
                    GetLogger()?.Debug($"Notification Email Sent To {emailTo} - From {emailFrom} - Subject : {emailSubject}");
                }

                return true;
            }
            catch (Exception ex)
            {
                Log.Error("Error sending e-mail", ex, typeof(SendMailHelper));
                return false;
            }
        }

        private static ILog GetLogger()
        {
            var log = LoggerFactory.GetLogger("Developer");
            return log;
        }

        /// <summary>
        /// Fills an specific MailAddressCollection with emails taken from an array of strings
        /// </summary>
        /// <param name="emails"></param>
        /// <param name="collection"></param>
        private static void FillMailAddressCollection(IEnumerable<string> emails, MailAddressCollection collection)
        {
            foreach (var email in emails)
                collection.Add(email);
        }

        private static IEnumerable<string> SplitEmails(string text)
        {
            return text
                .Split(Translate.TextByLanguage("EmailListSeparator", Context.Language, ",")
                    .ToCharArray()).Select(p => p.Trim()).Where(p => !string.IsNullOrEmpty(p)).ToArray();
        }
    }
}