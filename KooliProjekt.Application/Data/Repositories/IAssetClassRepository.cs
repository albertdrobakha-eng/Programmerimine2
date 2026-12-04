using Microsoft.EntityFrameworkCore;
namespace KooliProjekt.Application.Data.Repositories
{
    public interface IAssetClassRepository : IBaseRepository<AssetClass> { }
    public class AssetClassRepository : BaseRepository<AssetClass>, IAssetClassRepository
    {
        public AssetClassRepository(ApplicationDbContext dbContext) : base(dbContext) { }

    }
}
