using BG.Foundation.BumbleBeeScSettings.Extensions;
using BG.Foundation.Forms.CustomFields;
using BG.Foundation.Forms.Models;
using Sitecore;
using Sitecore.Configuration;
using Sitecore.Data;
using Sitecore.Data.Fields;
using Sitecore.Data.Items;
using Sitecore.Diagnostics;
using Sitecore.ExperienceForms.Models;
using Sitecore.ExperienceForms.Mvc.Models.Fields;
using Sitecore.ExperienceForms.Processing;
using Sitecore.Globalization;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Net.Mime;
using System.Text.RegularExpressions;
using System.Web;

namespace BG.Foundation.Forms.Utils
{
    public class EmailUtil
    {
        private string KeywordPrefix { get; set; }

        private string KeywordSuffix { get; set; }

        private string _spamEmail { get; set; }

        public string SpamEmail
        {
            get { return _spamEmail; }
            set { _spamEmail = value; }
        }

        private string _spamSubject { get; set; }

        public string SpamSubject
        {
            get { return _spamSubject; }
            set { _spamSubject = value; }
        }

        private List<string> _restrictedWords = new List<string>();

        public List<string> RestrictedWords
        {
            get { return _restrictedWords; }
            set { _restrictedWords = value; }
        }

        private List<string> _allowDomains = new List<string>();

        public List<string> AllowDomains
        {
            get { return _allowDomains; }
            set { _allowDomains = value; }
        }

        private Dictionary<string, string> _replacements { get; set; }

        private IEnumerable<Item> _controlledFormFieldTypes = new List<Item>();

        public IEnumerable<Item> ControlledFormFieldTypes
        {
            get { return _controlledFormFieldTypes; }
            set { _controlledFormFieldTypes = value; }
        }

        private IEnumerable<Item> _controlledSubmitEmailActions = new List<Item>();

        public IEnumerable<Item> ControlledSubmitEmailActions
        {
            get { return _controlledSubmitEmailActions; }
            set { _controlledSubmitEmailActions = value; }
        }

        private IEnumerable<Item> _controlledSubmitC360Actions = new List<Item>();

        public IEnumerable<Item> ControlledSubmitC360Actions
        {
            get { return _controlledSubmitC360Actions; }
            set { _controlledSubmitC360Actions = value; }
        }

        public EmailUtil()
        {
            _replacements = new Dictionary<string, string>();
        }

        public void AddReplacement(string key, string value)
        {
            if (!_replacements.ContainsKey(key))
            {
                _replacements.Add(key, value);
            }
        }

        public bool SendEmail(SendMailActionData data, FormSubmitContext formSubmitContext, string to = null)
        {
            if (data == null || data.ReferenceId == Guid.Empty)
            {
                return false;
            }

            var item = Context.Database.GetItem(new ID(data.ReferenceId));

            if (item == null)
            {
                return false;
            }

            var formItem = Context.Database.GetItem(new ID(formSubmitContext.FormId));

            if (formItem != null)
            {
                try
                {
                    var emailTemplate = new EmailMessage(item);
                    var emailMessage = BuildEmail(emailTemplate, formSubmitContext, to);

                    MainUtil.SendMail(emailMessage);

                    return true;
                }
                catch (Exception e)
                {
                    Log.Error($"[SendMail Action] Error sending e-mail based on template {data.ReferenceId}", e, this);
                    formSubmitContext.Abort();

                    return false;
                }
            }

            return false;
        }

        public bool PerformSpamCheck(Item formItem)
        {
            var spamControlField = (CheckboxField)formItem.Fields[Templates.FormSpamControl.SpamFields.SpamControlFieldID];

            if (spamControlField != null)
            {
                return spamControlField.Checked;
            }

            return false;
        }

        public MailMessage BuildEmail(EmailMessage emailTemplate, FormSubmitContext formSubmitContext, string to = null)
        {
            KeywordPrefix = Translate.TextByLanguage("KeywordPrefix", Context.Language, "{{");
            KeywordSuffix = Translate.TextByLanguage("KeywordSuffix", Context.Language, "}}");

            var regexPattern = $"{ KeywordPrefix }.*{ KeywordSuffix}";

            var emailMessage = new MailMessage
            {
                // Subject
                Subject = ReplaceKeywords(emailTemplate.Subject, formSubmitContext)
            };
            emailMessage.Subject = Regex.Replace(emailMessage.Subject, regexPattern, string.Empty); //remove tokens if they could not be replaced

            // From
            var emailsFrom = ReplaceKeywords(emailTemplate.From, formSubmitContext);

            if (!string.IsNullOrWhiteSpace(emailsFrom))
            {
                emailMessage.From = new MailAddress(emailsFrom);
            }

            // To
            var emailTo = string.IsNullOrWhiteSpace(to) ? ReplaceKeywords(emailTemplate.To, formSubmitContext) : to;
            emailTo = Regex.Replace(emailTo, regexPattern, string.Empty); //remove tokens if they could not be replaced
            if (!string.IsNullOrWhiteSpace(emailTo))
            {
                FillMailAddressCollection(SplitEmails(emailTo), emailMessage.To);
            }

            // CC
            var emailCc = ReplaceKeywords(emailTemplate.CC, formSubmitContext);
            emailCc = Regex.Replace(emailCc, regexPattern, string.Empty); //remove tokens if they could not be replaced
            if (!string.IsNullOrWhiteSpace(emailCc))
            {
                FillMailAddressCollection(SplitEmails(emailCc), emailMessage.CC);
            }

            // BCC
            var emailBcc = ReplaceKeywords(emailTemplate.BCC, formSubmitContext);
            emailBcc = Regex.Replace(emailBcc, regexPattern, string.Empty); //remove tokens if they could not be replaced
            if (!string.IsNullOrWhiteSpace(emailBcc))
            {
                FillMailAddressCollection(SplitEmails(emailBcc), emailMessage.Bcc);
            }

            // Text
            if (!string.IsNullOrEmpty(emailTemplate.BodyRichText))
            {
                var emailHtmlBody = ReplaceKeywords(emailTemplate.BodyRichText, formSubmitContext);
                emailHtmlBody = Replacements(emailHtmlBody);
                emailHtmlBody = Regex.Replace(emailHtmlBody, regexPattern, string.Empty); //remove tokens if they could not be replaced
                emailMessage.Body = emailHtmlBody;
                emailMessage.IsBodyHtml = true;
            }
            else
            {
                var emailTextBody = ReplaceKeywords(emailTemplate.BodyText, formSubmitContext);
                emailTextBody = Replacements(emailTextBody);
                emailTextBody = Regex.Replace(emailTextBody, regexPattern, string.Empty); //remove tokens if they could not be replaced
                emailMessage.Body = emailTextBody;
                emailMessage.IsBodyHtml = false;
            }

            AddAttachments(emailMessage, formSubmitContext);

            return emailMessage;
        }

        public MailMessage BuildRawEmail(FormSubmitContext formSubmitContext, Item formItem, string referrer)
        {
            var subjectLine = "Blocked Form Submission - Form Name: " + formItem.Name + " - " + _spamSubject;
            var subject = "<br>Form Name: " + formItem.Name + "<br>Form ID: " + formItem.ID;

            var body = "<table><tr><td colspan='2'>" + Constants.SettingsItems.SpamCheckTitleLine.Replace(Constants.SettingsItems.SubjectPlaceHolder, subject) + "</td></tr>";
            body += "<tr><td colspan='2'>" + Constants.SettingsItems.SpamCheckReferrerLine.Replace(Constants.SettingsItems.ReferrerPlaceHolder, referrer) + "</td></tr>";

            foreach (var formField in formSubmitContext.Fields)
            {
                body += "<tr><td>" + formField.Name + "</td><td>" + GetFormFieldValue(formField) + "</td></tr>";
            }

            body += "</table>";

            var emailMessage = new MailMessage(Constants.SettingsItems.SystemFromEmail, _spamEmail, subjectLine, body);
            emailMessage.IsBodyHtml = true;
            emailMessage.BodyEncoding = System.Text.Encoding.UTF8;

            return emailMessage;
        }

        private string Replacements(string str)
        {
            var returnString = str;

            foreach (var replacement in _replacements)
            {
                returnString = returnString.Replace($"{KeywordPrefix}{replacement.Key}{KeywordSuffix}", replacement.Value);
            }

            return returnString;
        }

        /// <summary>
        /// Fills an specific MailAddressCollection with emails taken from an array of strings
        /// </summary>
        /// <param name="emails"></param>
        /// <param name="collection"></param>
        private static void FillMailAddressCollection(IEnumerable<string> emails, MailAddressCollection collection)
        {
            foreach (var email in emails)
            {
                collection.Add(email);
            }
        }

        /// <summary>
        /// Splits a text divided by commas into an array of e-mails
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        private static IEnumerable<string> SplitEmails(string text)
        {
            return text
                .Split(Translate.TextByLanguage("EmailListSeparator", Context.Language, ",")
                    .ToCharArray()).Select(p => p.Trim()).Where(p => !string.IsNullOrEmpty(p)).ToArray();
        }

        /// <summary>
        /// Will parse a string replacing all keywords with content coming from the Form
        /// </summary>
        /// <param name="original"></param>
        /// <param name="formSubmitContext"></param>
        /// <returns></returns>
        private string ReplaceKeywords(string original, FormSubmitContext formSubmitContext)
        {
            var returnString = original;

            foreach (var viewModel in formSubmitContext.Fields)
            {
                returnString = returnString.Replace($"{KeywordPrefix}{viewModel.Name}{KeywordSuffix}", GetFormFieldValue(viewModel));
            }

            return returnString;
        }

        private string GetFormFieldValue(IViewModel viewModel)
        {
            var type = viewModel.GetType();
            string fieldValue;

            // InputViewModel<string> types
            if (type.IsSubclassOf(typeof(InputViewModel<string>)))
            {
                var field = (InputViewModel<string>)viewModel;
                fieldValue = field.Value;
            }
            // InputViewModel<List<string>> types
            else if (type.IsSubclassOf(typeof(InputViewModel<List<string>>)))
            {
                var field = (InputViewModel<List<string>>)viewModel;
                var dropMenuSelection = field.Value != null ? field.Value : new List<string>();
                fieldValue = string.Join(
                                                Translate.TextByLanguage("ListSeparator", Context.Language, ", "),
                                                dropMenuSelection
                                            );
            }
            // InputViewModel<bool> types
            else if (type.IsSubclassOf(typeof(InputViewModel<bool>)))
            {
                var field = (InputViewModel<bool>)viewModel;
                fieldValue = field.Value
                                        ? Translate.Text("CheckboxCheckedText")
                                        : Translate.Text("CheckboxUncheckedText");
            }
            // InputViewModel<DateTime?> types
            else if (type.IsSubclassOf(typeof(InputViewModel<DateTime?>)))
            {
                var field = (InputViewModel<DateTime?>)viewModel;
                fieldValue = field.Value?.ToString(Translate.Text("DateFormat"))
                                        ?? Translate.Text("CheckboxUncheckedText");
            }
            // InputViewModel<DateTime> types
            else if (type.IsSubclassOf(typeof(InputViewModel<DateTime>)))
            {
                var field = (InputViewModel<DateTime>)viewModel;
                fieldValue = field.Value.ToString(Translate.Text("DateFormat"));
            }
            // InputViewModel<double?> types
            else if (type.IsSubclassOf(typeof(InputViewModel<double?>)))
            {
                var field = (InputViewModel<double?>)viewModel;
                fieldValue = field.Value?.ToString(Translate.Text("DoubleFormatMask"));
            }
            else
            {
                fieldValue = string.Format(Translate.Text("UnsupportedFieldTypeErrorMessage"), type.FullName);
            }

            return fieldValue;
        }

        private static void AddAttachments(MailMessage message, FormSubmitContext formSubmitContext)
        {
            var folderExists = Directory.Exists(HttpContext.Current.Server.MapPath("~/attachments"));

            if (!folderExists)
            {
                return;
            }

            foreach (var viewModel in formSubmitContext.Fields)
            {
                var type = viewModel.GetType();

                if (type != typeof(FileUpload))
                {
                    continue;
                }

                var field = (FileUpload)viewModel;

                if (field.Value == null || field.Value.Equals(string.Empty))
                {
                    continue;
                }

                var attachment = new Attachment(field.Value, MediaTypeNames.Application.Octet);
                // Add time stamp information for the file.
                var disposition = attachment.ContentDisposition;
                disposition.CreationDate = File.GetCreationTime(field.Value);
                disposition.ModificationDate = File.GetLastWriteTime(field.Value);
                disposition.ReadDate = File.GetLastAccessTime(field.Value);
                message.Attachments.Add(attachment);
            }
        }

        public bool IsSpam(string combinedTextData, IEnumerable<string> restrictedWords, IEnumerable<string> allowDomains)
        {
            char[] whitespace = new char[] { ' ', '\t', '\r', '\n' };
            IEnumerable<string> textDataItimised = combinedTextData.Split(whitespace).ToList();

            if (allowDomains.Any())
            {
                Regex validateDataRegex = new Regex(Constants.SettingsItems.DomainsRegex);
                var domainsInTextBody = textDataItimised
                                                        .Where(x => validateDataRegex.IsMatch(x))
                                                        .Select(x => new UriBuilder(x).Uri.Host.Replace("www.", ""))
                                                        .ToList();

                if (domainsInTextBody.Except(allowDomains).Any())
                {
                    return true;
                }
            }

            if (restrictedWords.Any() && (textDataItimised.Where(p => restrictedWords.Any(p2 => p.ToLower().Equals(p2.ToLower())))).Any())
            {
                return true;
            }

            return false;
        }

        public void GetSpamControlEntities()
        {
            GetDataFromNameValueList(_restrictedWords, Constants.SettingsItems.RestrictedWordsPath, Templates.RestrictedWordsItem.ID, Templates.RestrictedWordsItem.Fields.RestrictedWords);
            GetDataFromNameValueList(_allowDomains, Constants.SettingsItems.AllowDomainsPath, Templates.AllowDomainsItem.ID, Templates.AllowDomainsItem.Fields.AllowDomains);

            GetControlledFormFieldTypes();
            GetControlledSubmitActions();
        }

        private void GetDataFromNameValueList(List<string> listOfValues, string path, ID itemId, ID itemChildrenId)
        {
            var itemPath = Settings.GetSetting(path);
            var itemFolder = ItemExtensions.GetItemByPath(itemPath);

            var itemData = itemFolder?.GetChildren().Where(x => x.TemplateID == itemId).ToList();

            if (itemData != null)
            {
                foreach (var item in itemData)
                {
                    var valueList = Sitecore.Web.WebUtil.ParseUrlParameters(item.Fields[itemChildrenId]?.Value);

                    if (valueList.HasKeys())
                    {
                        foreach (var value in valueList)
                        {
                            listOfValues.Add(valueList[value.ToString()]);
                        }
                    }
                }
            }
        }

        public void SetEmailForSpam(EmailMessage emailTemplate)
        {
            emailTemplate.Subject += " " + _spamSubject;
            emailTemplate.To = _spamEmail;
        }

        private void GetControlledFormFieldTypes()
        {
            var itemPath = Settings.GetSetting(Constants.SettingsItems.FieldTypesToControlPath);
            var itemFolder = ItemExtensions.GetItemByPath(itemPath);

            if (itemFolder != null && itemFolder.HasChildren)
            {
                var fieldTypesSpamControlledItem = itemFolder.GetChildren().FirstOrDefault(x => x.TemplateID == Templates.FormSpamControl.SpamFields.FieldTypesSpamControlledID);

                if (fieldTypesSpamControlledItem != null)
                {
                    _controlledFormFieldTypes = ItemExtensions.GetMultilistItems(fieldTypesSpamControlledItem, Templates.FormSpamControl.SpamFields.FormFieldsToCheck);
                }
            }
        }

        private void GetControlledSubmitActions()
        {
            var itemPath = Settings.GetSetting(Constants.SettingsItems.SubmitActionsToControlPath);
            var itemFolder = ItemExtensions.GetItemByPath(itemPath);

            if (itemFolder != null && itemFolder.HasChildren)
            {
                var submitActionsItem = itemFolder.GetChildren().FirstOrDefault(x => x.TemplateID == Templates.FormSpamControl.SpamFields.SubmitActionsToCatchID);

                if (submitActionsItem != null)
                {
                    _controlledSubmitEmailActions = ItemExtensions.GetMultilistItems(submitActionsItem, Templates.FormSpamControl.SpamFields.EmailActionsToCheckFor);
                    _controlledSubmitC360Actions = ItemExtensions.GetMultilistItems(submitActionsItem, Templates.FormSpamControl.SpamFields.C360ActionsToCheckFor);
                }
            }
        }

        public bool IsFieldControlled(IEnumerable<Item> fieldsToControlItems, IViewModel formField)
        {
            if (fieldsToControlItems.FirstOrDefault(x => x.ID == new ID(formField.FieldTypeItemId)) != null)
            {
                return true;
            }

            return false;
        }
    }
}