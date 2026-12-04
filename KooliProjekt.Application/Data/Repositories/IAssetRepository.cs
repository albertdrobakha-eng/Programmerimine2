using Microsoft.EntityFrameworkCore;
namespace KooliProjekt.Application.Data.Repositories
{
    public interface IAssetRepository : IBaseRepository<Asset> { }
    public class AssetRepository : BaseRepository<Asset>, IAssetRepository
    {
        public AssetRepository(ApplicationDbContext dbContext) : base(dbContext) { }
        public override System.Linq.IQueryable<Asset> Query => base.Query.Include(x => x.Portfolio).Include(x => x.AssetClass);
    }
}
