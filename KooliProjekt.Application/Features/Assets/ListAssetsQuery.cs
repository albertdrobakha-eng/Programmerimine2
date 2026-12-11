using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Assets
{
    public class ListAssetsQuery : IRequest<OperationResult<PagedResult<AssetDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string Name { get; set; }
        public string Ticker { get; set; }
        public int? PortfolioId { get; set; }
        public int? AssetClassId { get; set; }
    }
}
