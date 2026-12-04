using Microsoft.EntityFrameworkCore;
namespace KooliProjekt.Application.Data.Repositories
{
    public interface IMonthlyValueRepository : IBaseRepository<MonthlyValue> { }
    public class MonthlyValueRepository : BaseRepository<MonthlyValue>, IMonthlyValueRepository
    {
        public MonthlyValueRepository(ApplicationDbContext dbContext) : base(dbContext) { }
        public override System.Linq.IQueryable<MonthlyValue> Query => base.Query.Include(x => x.Asset);
    }
}
