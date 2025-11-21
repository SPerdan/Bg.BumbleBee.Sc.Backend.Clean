using Sitecore.DataExchange.DataAccess;
using Sitecore.DataExchange.Providers.DynamicsCrm.Converters.DataAccess.ValueAccessors;
using Sitecore.DataExchange.Repositories;
using Sitecore.Services.Core.Model;
using System.Diagnostics.CodeAnalysis;

namespace BG.Foundation.DataExchange.Converters.DataAccess.Readers
{
    [ExcludeFromCodeCoverage]
    public class DynamicsEntityAttributeValueAccessorConverter : EntityAttributeValueAccessorConverter
    {
        public DynamicsEntityAttributeValueAccessorConverter(IItemModelRepository repository) : base(repository)
        {
        }

        protected override IValueReader GetValueReader(ItemModel source)
        {
            if (base.GetValueReader(source) is CustomStringValueReader valueReader)
            {
                valueReader.AttributeName = this.GetAttributeName(source);
                return valueReader;
            }

            return base.GetValueReader(source);
        }
    }
}