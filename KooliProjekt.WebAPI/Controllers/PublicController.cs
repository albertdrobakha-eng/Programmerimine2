using System.Threading.Tasks;
using KooliProjekt.Application.Features.Public;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace KooliProjekt.WebAPI.Controllers
{
    public class PublicController : ApiControllerBase
    {
        private readonly IMediator _mediator;
        public PublicController(IMediator mediator) { _mediator = mediator; }

        [HttpGet("my/portfolios")]
        public async Task<IActionResult> MyPortfolios() => Result(await _mediator.Send(new MyPortfoliosQuery()));

        [HttpGet("my/portfolios/{id:int}")]
        public async Task<IActionResult> MyPortfolio(int id) => Result(await _mediator.Send(new GetMyPortfolioQuery { Id = id }));

        [HttpGet("asset-classes")]
        public async Task<IActionResult> AssetClasses() => Result(await _mediator.Send(new GetPublicAssetClassesQuery()));

        [HttpPost("my/portfolios")]
        public async Task<IActionResult> CreatePortfolio([FromBody] CreateMyPortfolioCommand command) => Result(await _mediator.Send(command));

        [HttpDelete("my/portfolios/{id:int}")]
        public async Task<IActionResult> DeletePortfolio(int id) => Result(await _mediator.Send(new DeleteMyPortfolioCommand { Id = id }));

        [HttpPost("my/portfolios/{id:int}/assets")]
        public async Task<IActionResult> AddAsset(int id, [FromBody] AddAssetToMyPortfolioCommand command)
        {
            command.PortfolioId = id;
            return Result(await _mediator.Send(command));
        }

        [HttpDelete("my/assets/{id:int}")]
        public async Task<IActionResult> RemoveAsset(int id) => Result(await _mediator.Send(new RemoveMyAssetCommand { Id = id }));

        [HttpGet("my/monthly-history")]
        public async Task<IActionResult> MonthlyHistory() => Result(await _mediator.Send(new GetMyMonthlyHistoryQuery()));

        [HttpPost("my/monthly-history")]
        public async Task<IActionResult> AddMonthlyValue([FromBody] AddMyMonthlyValueCommand command) => Result(await _mediator.Send(command));
    }
}
