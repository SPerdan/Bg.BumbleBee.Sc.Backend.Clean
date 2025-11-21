using System.Collections.Generic;
using System.Text;

namespace BG.Foundation.ContentImport.Services
{
    public interface IImportService<in TEntity>
    {
        void ImportItems(IEnumerable<TEntity> entities, ref StringBuilder info);

        void ImportItem(TEntity entity, ref StringBuilder info);
    }
}