namespace KooliProjekt.Application.Data.Repositories
{
    public interface IUnitOfWork
    {
        IUserRepository Users { get; }
        IPortfolioRepository Portfolios { get; }
        IAssetClassRepository AssetClasses { get; }
        IAssetRepository Assets { get; }
        IMonthlyValueRepository MonthlyValues { get; }
        System.Threading.Tasks.Task<int> SaveChangesAsync(System.Threading.CancellationToken cancellationToken = default);
    }
}
