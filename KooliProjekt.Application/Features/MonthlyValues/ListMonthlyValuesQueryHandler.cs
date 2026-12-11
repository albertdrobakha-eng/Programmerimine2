using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.MonthlyValues
{
    public class ListMonthlyValuesQueryHandler : IRequestHandler<ListMonthlyValuesQuery, OperationResult<PagedResult<MonthlyValueDto>>>
    {
        private readonly ApplicationDbContext _dbContext;

        public ListMonthlyValuesQueryHandler(ApplicationDbContext dbContext) => _dbContext = dbContext;

        public async Task<OperationResult<PagedResult<MonthlyValueDto>>> Handle(ListMonthlyValuesQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<MonthlyValueDto>>();
            result.Value = PagedResult<MonthlyValueDto>.Empty(request.PageSize);
            if (request.AssetId <= 0 || request.YearFrom < 1 || request.YearTo > 9999 || request.Month < 1 || request.Month > 12 || (request.YearFrom.HasValue && request.YearTo.HasValue && request.YearFrom > request.YearTo) || (request.MinTotal.HasValue && request.MaxTotal.HasValue && request.MinTotal > request.MaxTotal)) return result;

            var query = _dbContext.MonthlyValues.AsNoTracking().AsQueryable();
            if (request.AssetId.HasValue) query = query.Where(x => x.AssetId == request.AssetId.Value);
            if (!string.IsNullOrWhiteSpace(request.Ticker)) { var ticker = request.Ticker.Trim(); query = query.Where(x => x.Asset.Ticker.Contains(ticker)); }
            if (request.YearFrom.HasValue) query = query.Where(x => x.Year >= request.YearFrom.Value);
            if (request.YearTo.HasValue) query = query.Where(x => x.Year <= request.YearTo.Value);
            if (request.Month.HasValue) query = query.Where(x => x.Month == request.Month.Value);
            if (request.MinTotal.HasValue) query = query.Where(x => x.Total >= request.MinTotal.Value);
            if (request.MaxTotal.HasValue) query = query.Where(x => x.Total <= request.MaxTotal.Value);

            result.Value = await query.OrderByDescending(x => x.Year).ThenByDescending(x => x.Month)
                .Select(x => new MonthlyValueDto { Id = x.Id, AssetId = x.AssetId, AssetName = x.Asset.Name, Ticker = x.Asset.Ticker, Year = x.Year, Month = x.Month, Quantity = x.Quantity, Value = x.Value, Total = x.Total })
                .GetPagedAsync(request.Page, request.PageSize);
            return result;
        }
    }
}
