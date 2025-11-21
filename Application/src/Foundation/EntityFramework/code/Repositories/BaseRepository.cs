using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;


namespace BG.Foundation.EntityFramework.Repositories
{
    public class BaseRepository<TEntity> : IDisposable, IBaseRepository<TEntity> where TEntity : class
    {
        private readonly DbSet<TEntity> _dbSet;
        private readonly UserProfileContext _dbContext;

        protected BaseRepository(UserProfileContext context)
        {
            _dbContext = context;
            _dbSet = context.Set<TEntity>();
        }

        public bool Any(Expression<Func<TEntity, bool>> filter = null)
        {
            return filter != null ? _dbSet.Any(filter) : _dbSet.Any();
        }

        public IEnumerable<TEntity> Get(
            Expression<Func<TEntity, bool>> filter = null,
            Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>> orderBy = null)
        {
            IQueryable<TEntity> query = _dbSet;

            if (filter != null)
            {
                query = query.Where(filter);
            }

            return orderBy != null ? orderBy(query).ToList() : query.ToList();
        }

        public TEntity GetById(object id)
        {
            return _dbSet.Find(id);
        }

        public void Insert(TEntity entity, bool saved = false)
        {
            _dbSet.Add(entity);
            if (saved)
            {
                SaveChanges();
            }
        }

        public void Delete(object id, bool saved = false)
        {
            var entityToDelete = _dbSet.Find(id);
            Delete(entityToDelete, saved);
        }

        public void Delete(TEntity entityToDelete, bool saved = false)
        {
            _dbSet.Remove(entityToDelete);
            if (saved)
            {
                SaveChanges();
            }
        }

        public void Delete(IEnumerable<TEntity> entitiesToDelete, bool saved = false)
        {
            _dbSet.RemoveRange(entitiesToDelete);
            if (saved)
            {
                SaveChanges();
            }
        }

        public void Update(TEntity entityToUpdate, bool saved = false)
        {
            _dbSet.Attach(entityToUpdate);
            _dbContext.Entry(entityToUpdate).State = EntityState.Modified;
            if (saved)
            {
                SaveChanges();
            }
        }
        public void SaveChanges()
        {
            _dbContext.SaveChanges();
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            _dbContext?.Dispose();
        }
    }
}