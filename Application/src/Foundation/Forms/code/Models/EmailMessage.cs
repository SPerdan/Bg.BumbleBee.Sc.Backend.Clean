using Sitecore.Data.Items;
using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.Forms.Models
{
    [ExcludeFromCodeCoverage]
    public class EmailMessage
    {

        public EmailMessage(Item emailItem)
        {
            if (emailItem != null)
            {
                Subject = emailItem.Fields[Templates.EmailTemplate.SubjectFieldID].Value;
                To = emailItem.Fields[Templates.EmailTemplate.ToFieldID].Value;
                From = emailItem.Fields[Templates.EmailTemplate.FromFieldID].Value;
                CC = emailItem.Fields[Templates.EmailTemplate.CCFieldID].Value;
                BCC = emailItem.Fields[Templates.EmailTemplate.BCCFieldID].Value;
                BodyRichText = emailItem.Fields[Templates.EmailTemplate.BodyRichTextFieldID].Value;
                BodyText = emailItem.Fields[Templates.EmailTemplate.BodyTextTextFieldID].Value;
            }
            else
            {
                Subject = "{Subject}";
                To = "To";
                From = "From";
                CC = "{CC}";
                BCC = "{BCC}";
                BodyRichText = string.Empty;
                BodyText = string.Empty;

            }
        }

        public string Subject
        { get; set; }
        public string To
        { get; set; }
        public string From
        { get; set; }
        public string CC
        { get; set; }
        public string BCC
        { get; set; }
        public string BodyRichText
        { get; set; }
        public string BodyText
        { get; set; }

    }
}