using Sitecore.DataExchange;
using Sitecore.DataExchange.Converters;
using Sitecore.DataExchange.DataAccess;
using Sitecore.DataExchange.Repositories;
using Sitecore.Services.Core.Model;
using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.DataExchange.Converters.DataAccess.Readers
{
    [ExcludeFromCodeCoverage]
    public class CustomNullStringValueReader : BaseItemModelConverter<IValueReader>
    {
        public CustomNullStringValueReader(IItemModelRepository repository) : base(repository)
        {

        }
        protected override ConvertResult<IValueReader> ConvertSupportedItem(ItemModel source)
        {
            return this.PositiveResult(new CustomNullValueReader());
        }
    }
}