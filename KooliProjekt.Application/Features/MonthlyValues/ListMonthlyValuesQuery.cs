using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.MonthlyValues
{
    public class ListMonthlyValuesQuery : IRequest<OperationResult<PagedResult<MonthlyValueDto>>>
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public int? AssetId { get; set; }
        public string Ticker { get; set; }
        public int? YearFrom { get; set; }
        public int? YearTo { get; set; }
        public int? Month { get; set; }
        public decimal? MinTotal { get; set; }
        public decimal? MaxTotal { get; set; }
    }
}
