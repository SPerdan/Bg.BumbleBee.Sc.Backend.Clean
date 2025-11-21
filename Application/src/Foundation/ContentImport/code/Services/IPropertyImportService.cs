using System.Collections.Generic;
using BG.Foundation.ContentImport.Models;

namespace BG.Foundation.ContentImport.Services
{
    public interface IPropertyImportService
    {
        PropertiesImportStatus ImportItems(IEnumerable<PropertyItem> propertyItems);

        void ImportItem(PropertyItem propertyItem);
    }
}