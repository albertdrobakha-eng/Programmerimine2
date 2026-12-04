using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
namespace KooliProjekt.Application.Features.Assets
{
 public class DeleteAssetCommandHandler : IRequestHandler<DeleteAssetCommand, OperationResult>
 {
  private readonly IUnitOfWork _unitOfWork;
  public DeleteAssetCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;
  public async Task<OperationResult> Handle(DeleteAssetCommand request, CancellationToken cancellationToken)
  {
   var result = new OperationResult();
   var item = await _unitOfWork.Assets.GetByIdAsync(request.Id, cancellationToken);
   if (item == null) return result.AddPropertyError(nameof(request.Id), "Asset was not found.");
   await _unitOfWork.MonthlyValues.Query.Where(x => x.AssetId == request.Id).ExecuteDeleteAsync(cancellationToken);
   _unitOfWork.Assets.Remove(item);
   await _unitOfWork.SaveChangesAsync(cancellationToken);
   return result;
  }
 }
}


