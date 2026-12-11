using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Assets
{
    public class ListAssetsQueryHandler : IRequestHandler<ListAssetsQuery, OperationResult<PagedResult<AssetDto>>>
    {
        private readonly ApplicationDbContext _dbContext;

        public ListAssetsQueryHandler(ApplicationDbContext dbContext) => _dbContext = dbContext;

        public async Task<OperationResult<PagedResult<AssetDto>>> Handle(ListAssetsQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<AssetDto>>();
            result.Value = PagedResult<AssetDto>.Empty(request.PageSize);
            if (request.PortfolioId <= 0 || request.AssetClassId <= 0) return result;

            var query = _dbContext.Assets.AsNoTracking().AsQueryable();
            if (!string.IsNullOrWhiteSpace(request.Name)) { var name = request.Name.Trim(); query = query.Where(x => x.Name.Contains(name)); }
            if (!string.IsNullOrWhiteSpace(request.Ticker)) { var ticker = request.Ticker.Trim(); query = query.Where(x => x.Ticker.Contains(ticker)); }
            if (request.PortfolioId.HasValue) query = query.Where(x => x.PortfolioId == request.PortfolioId.Value);
            if (request.AssetClassId.HasValue) query = query.Where(x => x.AssetClassId == request.AssetClassId.Value);

            result.Value = await query.OrderBy(x => x.Name)
                .Select(x => new AssetDto { Id = x.Id, Name = x.Name, Ticker = x.Ticker, PortfolioId = x.PortfolioId, PortfolioName = x.Portfolio.Name, AssetClassId = x.AssetClassId, AssetClassName = x.AssetClass.Name })
                .GetPagedAsync(request.Page, request.PageSize);
            return result;
        }
    }
}
