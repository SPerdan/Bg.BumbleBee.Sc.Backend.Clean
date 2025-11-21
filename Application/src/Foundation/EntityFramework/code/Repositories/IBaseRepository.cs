using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

namespace BG.Foundation.EntityFramework.Repositories
{
    public interface IBaseRepository<TEntity> where TEntity : class
    {
        IEnumerable<TEntity> Get(
            Expression<Func<TEntity, bool>> filter = null,
            Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderBy = null);

        TEntity GetById(object id);
        void Insert(TEntity entity, bool saved = false);
        void Delete(object id, bool saved = false);
        void Delete(TEntity entityToDelete, bool saved = false);
        void Delete(IEnumerable<TEntity> entitiesToDelete, bool saved = false);
        void Update(TEntity entityToUpdate, bool saved = false);
        bool Any(Expression<Func<TEntity, bool>> filter = null);
        void SaveChanges();
    }
}
