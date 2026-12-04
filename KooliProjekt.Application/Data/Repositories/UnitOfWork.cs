using System.Threading;
using System.Threading.Tasks;
namespace KooliProjekt.Application.Data.Repositories
{
    public sealed class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _dbContext;
        public UnitOfWork(ApplicationDbContext dbContext, IUserRepository users, IPortfolioRepository portfolios, IAssetClassRepository assetClasses, IAssetRepository assets, IMonthlyValueRepository monthlyValues)
        { _dbContext = dbContext; Users = users; Portfolios = portfolios; AssetClasses = assetClasses; Assets = assets; MonthlyValues = monthlyValues; }
        public IUserRepository Users { get; }
        public IPortfolioRepository Portfolios { get; }
        public IAssetClassRepository AssetClasses { get; }
        public IAssetRepository Assets { get; }
        public IMonthlyValueRepository MonthlyValues { get; }
        public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) => _dbContext.SaveChangesAsync(cancellationToken);
    }
}
