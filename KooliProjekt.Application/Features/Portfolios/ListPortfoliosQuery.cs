using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Portfolios
{
    public class ListPortfoliosQuery : IRequest<OperationResult<PagedResult<PortfolioDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string Name { get; set; }
        public int? OwnerId { get; set; }
        public int? MinAssetCount { get; set; }
        public int? MaxAssetCount { get; set; }
        public bool? IsEmpty { get; set; }
    }
}
