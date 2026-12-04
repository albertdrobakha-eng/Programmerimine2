using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
namespace KooliProjekt.Application.Data.Repositories
{
    public abstract class BaseRepository<T> : IBaseRepository<T> where T : class
    {
        protected ApplicationDbContext DbContext { get; }
        public virtual IQueryable<T> Query => DbContext.Set<T>();
        protected BaseRepository(ApplicationDbContext dbContext) => DbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        public virtual Task<T> GetByIdAsync(int id, CancellationToken cancellationToken = default) => DbContext.Set<T>().FindAsync(new object[] { id }, cancellationToken).AsTask();
        public void Add(T entity) => DbContext.Set<T>().Add(entity);
        public void Remove(T entity) => DbContext.Set<T>().Remove(entity);
    }
}
