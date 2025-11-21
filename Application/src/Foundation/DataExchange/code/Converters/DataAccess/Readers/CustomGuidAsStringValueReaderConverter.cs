using Sitecore.DataExchange.Attributes;
using Sitecore.DataExchange.Converters.DataAccess.Readers;
using Sitecore.DataExchange.DataAccess.Readers;
using Sitecore.DataExchange.Extensions;
using Sitecore.DataExchange.Repositories;
using Sitecore.Services.Core.Model;
using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.DataExchange.Converters.DataAccess.Readers
{
    [ExcludeFromCodeCoverage]
    [SupportedIds("{17615BCA-84F5-4461-A515-30BE4E9A912D}")]
    public class CustomGuidAsStringValueReaderConverter : GuidAsStringValueReaderConverter
    {
        public CustomGuidAsStringValueReaderConverter(IItemModelRepository repository)
            : base(repository)
        {
        }

        protected override GuidAsStringValueReader GetValueReader(ItemModel source)
        {
            string str = null;
            var flag = false;
            var referenceAsModel = GetReferenceAsModel(source, "Format");
            if (referenceAsModel == null)
            {
                return new GuidAsStringValueReader
                {
                    Format = null,
                    UpperCase = false
                };
            }

            var itemId = referenceAsModel.GetItemId();
            if (itemId == TemplateIds.GuidFormatItemIds.DigitsOnly_LowerCase)
            {
                str = "N";
            }
            else if (itemId == TemplateIds.GuidFormatItemIds.DigitsOnly_UpperCase)
            {
                str = "N";
                flag = true;
            }
            else if (itemId == TemplateIds.GuidFormatItemIds.DigitsWithHypensWithBraces_LowerCase)
            {
                str = "B";
            }
            else if (itemId == TemplateIds.GuidFormatItemIds.DigitsWithHypensWithBraces_UpperCase)
            {
                str = "B";
                flag = true;
            }
            else if (itemId == TemplateIds.GuidFormatItemIds.DigitsWithHypensWithParentheses_LowerCase)
            {
                str = "P";
            }
            else if (itemId == TemplateIds.GuidFormatItemIds.DigitsWithHypensWithParentheses_UpperCase)
            {
                str = "P";
                flag = true;
            }
            else if (itemId == TemplateIds.GuidFormatItemIds.DigitsWithHyphens_LowerCase)
            {
                str = "D";
            }
            else if (itemId == TemplateIds.GuidFormatItemIds.DigitsWithHyphens_UpperCase)
            {
                str = "D";
                flag = true;
            }
            else if (itemId == TemplateIds.GuidFormatItemIds.HexadecimalValue)
            {
                str = "X";
            }
            return new CustomGuidAsStringValueReader()
            {
                Format = str,
                UpperCase = flag
            };
        }
    }
}