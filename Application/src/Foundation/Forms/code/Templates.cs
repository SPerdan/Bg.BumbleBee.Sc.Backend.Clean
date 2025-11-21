using Sitecore.Data;
using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.Forms
{
    [ExcludeFromCodeCoverage]
    public static class Templates
    {
        public static class EmailTemplate
        {
            public static readonly ID SubjectFieldID = new ID("{EFC5284A-964C-4263-A524-BA6432660058}");
            public static readonly ID FromFieldID = new ID("{C6C97A9B-EFBA-452A-B555-428D37835DD6}");
            public static readonly ID ToFieldID = new ID("{4B93300B-FBCC-4AB6-9B07-2F21DB0892B2}");
            public static readonly ID CCFieldID = new ID("{980BC4F4-867C-4760-B666-71FB4DD6E6B0}");
            public static readonly ID BCCFieldID = new ID("{28772BCA-10EF-4149-98DC-4D339E6080B7}");
            public static readonly ID BodyRichTextFieldID = new ID("{A52B2D20-6B6E-4963-A4A7-FC90A0DDE503}");
            public static readonly ID BodyTextTextFieldID = new ID("{C5FC824D-2854-4681-9DD7-495354278F6D}");
        }

        public static class CustomFormHtmlAreaField
        {
            public static readonly ID HtmlTextfieldID = new ID("{6E4D02C3-D01D-40C5-B333-01521B85567D}");
            public static readonly ID ScriptTextfieldID = new ID("{6C7242C3-DDF1-4635-AA80-65C069E5F34E}");
        }

        public static class RestrictedWordsItem
        {
            public static readonly ID ID = new ID("{A2C09F0A-F871-4822-985A-940D35AF4255}");

            public static class Fields
            {
                public static readonly ID RestrictedWords = new ID("{3DDC491A-7BB7-4C1E-9978-3146B50FC514}");
            }
        }

        public static class AllowDomainsItem
        {
            public static readonly ID ID = new ID("{924F07E8-077B-4687-8B42-E60CC2C9B2AC}");

            public static class Fields
            {
                public static readonly ID AllowDomains = new ID("{4A3B979F-E14C-4D7B-B8C6-C47B476336E3}");
            }
        }

        public static class FormSpamControl
        {
            public static class SpamFields
            {
                public static readonly ID SpamControlFieldID = new ID("{EC964905-E36F-4DC5-B1F1-D8C0149838C7}");
                public static readonly ID SpamEmailFieldID = new ID("{81C12774-8836-4185-B5BF-F83D934ACB5A}");
                public static readonly ID SpamSubjectFieldID = new ID("{46FD58F8-2966-4CA3-99BA-52518201C0CA}");
                public static readonly ID FieldTypesSpamControlledID = new ID("{77D68B68-1979-4765-88F9-9A98AFF0F7F3}");
                public static readonly ID FormFieldsToCheck = new ID("{A5CF5FEC-1F34-44BC-8CB9-178AF958323F}");
                public static readonly ID SubmitActionsToCatchID = new ID("{50077A45-0E83-4FBF-AA0C-0DFBCAD84422}");
                public static readonly ID EmailActionsToCheckFor = new ID("{B2DC2091-AABA-4FF7-BC3C-61D37465A95C}");
                public static readonly ID C360ActionsToCheckFor = new ID("{60035EDB-00CC-4D95-AE76-41024EDAACE3}");
            }
        }

        public static class IfaContact
        {
            public static readonly ID ID = new ID("{11E98A87-0612-4D9B-ADDA-2B426E3480AD}");

            public static class Fields
            {
                public static readonly ID Label = new ID("{FAD4E2AE-134C-4E0F-87C1-3736CB38E1AA}");
                public static readonly ID CaptionText = new ID("{E12E7B47-8AC4-48CB-B7AC-CE76E14F42BE}");
                public static readonly ID Url = new ID("{7492D2B7-7821-4020-A30F-A4D9BC06D2E6}");
            }
        }

        public static class Form
        {
            public static readonly ID ID = new ID("{6ABEE1F2-4AB4-47F0-AD8B-BDB36F37F64C}");
        }
    }
}