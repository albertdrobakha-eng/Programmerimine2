using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.AssetClasses
{
    public class ListAssetClassesQueryHandler : IRequestHandler<ListAssetClassesQuery, OperationResult<PagedResult<AssetClassDto>>>
    {
        private readonly ApplicationDbContext _dbContext;

        public ListAssetClassesQueryHandler(ApplicationDbContext dbContext) => _dbContext = dbContext;

        public async Task<OperationResult<PagedResult<AssetClassDto>>> Handle(ListAssetClassesQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<PagedResult<AssetClassDto>>();
            result.Value = PagedResult<AssetClassDto>.Empty(request.PageSize);
            if (request.MinAssetCount < 0 || request.MaxAssetCount < 0 || (request.MinAssetCount.HasValue && request.MaxAssetCount.HasValue && request.MinAssetCount > request.MaxAssetCount)) return result;

            var query = _dbContext.AssetClasses.AsNoTracking().AsQueryable();
            if (!string.IsNullOrWhiteSpace(request.Name)) { var name = request.Name.Trim(); query = query.Where(x => x.Name.Contains(name)); }
            if (request.MinAssetCount.HasValue) query = query.Where(x => x.Assets.Count >= request.MinAssetCount.Value);
            if (request.MaxAssetCount.HasValue) query = query.Where(x => x.Assets.Count <= request.MaxAssetCount.Value);
            if (request.IsEmpty == true) query = query.Where(x => !x.Assets.Any());
            if (request.IsEmpty == false) query = query.Where(x => x.Assets.Any());

            result.Value = await query.OrderBy(x => x.Name)
                .Select(x => new AssetClassDto { Id = x.Id, Name = x.Name, AssetCount = x.Assets.Count })
                .GetPagedAsync(request.Page, request.PageSize);
            return result;
        }
    }
}
