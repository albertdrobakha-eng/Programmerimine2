using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
namespace KooliProjekt.Application.Features.AssetClasses
{
 public class DeleteAssetClassCommandHandler : IRequestHandler<DeleteAssetClassCommand, OperationResult>
     {
      private readonly IUnitOfWork _unitOfWork;
      public DeleteAssetClassCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;
      public async Task<OperationResult> Handle(DeleteAssetClassCommand request, CancellationToken cancellationToken)
          {
           var result = new OperationResult();
           var item = await _unitOfWork.AssetClasses.GetByIdAsync(request.Id, cancellationToken);
           if (item == null) return result.AddPropertyError(nameof(request.Id), "AssetClass was not found.");
           if (await _unitOfWork.Assets.Query.AnyAsync(x => x.AssetClassId == request.Id, cancellationToken)) return result.AddPropertyError(nameof(request.Id), "Asset class is assigned to assets.");
           _unitOfWork.AssetClasses.Remove(item);
           await _unitOfWork.SaveChangesAsync(cancellationToken);
           return result;
          }
     }
}


