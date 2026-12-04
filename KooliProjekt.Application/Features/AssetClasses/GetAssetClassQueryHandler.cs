using System.Threading;
using System.Threading.Tasks;
using System.Linq;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Dto;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.AssetClasses
{
    public class GetAssetClassQueryHandler : IRequestHandler<GetAssetClassQuery, OperationResult<AssetClassDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetAssetClassQueryHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

        public async Task<OperationResult<AssetClassDto>> Handle(GetAssetClassQuery request, CancellationToken cancellationToken)
        {
            var result = new OperationResult<AssetClassDto>();
            result.Value = await _unitOfWork.AssetClasses.Query.AsNoTracking().Where(x => x.Id == request.Id)
                .Select(x => new AssetClassDto { Id = x.Id, Name = x.Name, AssetCount = x.Assets.Count })
                .FirstOrDefaultAsync(cancellationToken);
            return result;
        }
    }
}



