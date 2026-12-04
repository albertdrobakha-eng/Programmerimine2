using Microsoft.EntityFrameworkCore;
namespace KooliProjekt.Application.Data.Repositories
{
    public interface IPortfolioRepository : IBaseRepository<Portfolio> { }
    public class PortfolioRepository : BaseRepository<Portfolio>, IPortfolioRepository
    {
        public PortfolioRepository(ApplicationDbContext dbContext) : base(dbContext) { }
        public override System.Linq.IQueryable<Portfolio> Query => base.Query.Include(x => x.Assets);
    }
}
