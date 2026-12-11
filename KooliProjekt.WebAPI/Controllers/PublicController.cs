using System.Threading.Tasks;
using KooliProjekt.Application.Features.Public;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace KooliProjekt.WebAPI.Controllers
{
    public class PublicController : ApiControllerBase
    {
        private static readonly JsonSerializerSettings SerializerSettings = new JsonSerializerSettings
        {
            ContractResolver = new CamelCasePropertyNamesContractResolver(),
            NullValueHandling = NullValueHandling.Ignore
        };

        private readonly IMediator _mediator;
        public PublicController(IMediator mediator) { _mediator = mediator; }

        private IActionResult PublicResult(OperationResult result)
        {
            var content = JsonConvert.SerializeObject(result, SerializerSettings);
            return new ContentResult { Content = content, ContentType = "application/json", StatusCode = result.HasErrors ? 400 : 200 };
        }

        private IActionResult PublicResult<T>(OperationResult<T> result)
        {
            if (result.HasErrors) return new ContentResult { Content = JsonConvert.SerializeObject(result, SerializerSettings), ContentType = "application/json", StatusCode = 400 };
            if (result.Value == null) return NotFound();
            return new ContentResult { Content = JsonConvert.SerializeObject(result, SerializerSettings), ContentType = "application/json", StatusCode = 200 };
        }

        [HttpGet("my/portfolios")]
        public async Task<IActionResult> MyPortfolios() => PublicResult(await _mediator.Send(new MyPortfoliosQuery()));

        [HttpGet("my/portfolios/{id:int}")]
        public async Task<IActionResult> MyPortfolio(int id) => PublicResult(await _mediator.Send(new GetMyPortfolioQuery { Id = id }));

        [HttpGet("asset-classes")]
        public async Task<IActionResult> AssetClasses() => PublicResult(await _mediator.Send(new GetPublicAssetClassesQuery()));

        [HttpPost("my/portfolios")]
        public async Task<IActionResult> CreatePortfolio([FromBody] CreateMyPortfolioCommand command)
        {
            if (command == null) return BadRequest("Portfelli nimi on kohustuslik.");
            return PublicResult(await _mediator.Send(command));
        }

        [HttpPut("my/portfolios/{id:int}")]
        public async Task<IActionResult> RenamePortfolio(int id, [FromBody] RenameMyPortfolioCommand command)
        {
            if (command == null) return BadRequest("Portfelli nimi on kohustuslik.");
            command.Id = id;
            return PublicResult(await _mediator.Send(command));
        }

        [HttpDelete("my/portfolios/{id:int}")]
        public async Task<IActionResult> DeletePortfolio(int id) => PublicResult(await _mediator.Send(new DeleteMyPortfolioCommand { Id = id }));

        [HttpPost("my/portfolios/{id:int}/assets")]
        public async Task<IActionResult> AddAsset(int id, [FromBody] AddAssetToMyPortfolioCommand command)
        {
            if (command == null) return BadRequest("Vara andmed on kohustuslikud.");
            command.PortfolioId = id;
            return PublicResult(await _mediator.Send(command));
        }

        [HttpPut("my/assets/{id:int}")]
        public async Task<IActionResult> UpdateAsset(int id, [FromBody] UpdateMyAssetCommand command)
        {
            if (command == null) return BadRequest("Vara andmed on kohustuslikud.");
            command.Id = id;
            return PublicResult(await _mediator.Send(command));
        }

        [HttpDelete("my/assets/{id:int}")]
        public async Task<IActionResult> RemoveAsset(int id) => PublicResult(await _mediator.Send(new RemoveMyAssetCommand { Id = id }));

        [HttpGet("my/monthly-history")]
        public async Task<IActionResult> MonthlyHistory() => PublicResult(await _mediator.Send(new GetMyMonthlyHistoryQuery()));

        [HttpPost("my/monthly-history")]
        public async Task<IActionResult> AddMonthlyValue([FromBody] AddMyMonthlyValueCommand command)
        {
            if (command == null) return BadRequest("Kuuväärtuse andmed on kohustuslikud.");
            return PublicResult(await _mediator.Send(command));
        }

        [HttpPut("my/monthly-history/{id:int}")]
        public async Task<IActionResult> UpdateMonthlyValue(int id, [FromBody] UpdateMyMonthlyValueCommand command)
        {
            if (command == null) return BadRequest("Kuuväärtuse andmed on kohustuslikud.");
            command.Id = id;
            return PublicResult(await _mediator.Send(command));
        }

        [HttpDelete("my/monthly-history/{id:int}")]
        public async Task<IActionResult> DeleteMonthlyValue(int id) => PublicResult(await _mediator.Send(new DeleteMyMonthlyValueCommand { Id = id }));
    }
}
