using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
namespace KooliProjekt.Application.Features.Assets
{
 public class SaveAssetCommandHandler : IRequestHandler<SaveAssetCommand, OperationResult>
 {
  private readonly IUnitOfWork _unitOfWork;
  public SaveAssetCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;
  public async Task<OperationResult> Handle(SaveAssetCommand request, CancellationToken cancellationToken)
  {
   var result = new OperationResult();
   Asset item;
   if (request.Id == 0) { item = new Asset(); _unitOfWork.Assets.Add(item); }
   else { item = await _unitOfWork.Assets.GetByIdAsync(request.Id, cancellationToken); if (item == null) return result.AddPropertyError(nameof(request.Id), "Asset was not found."); }
   if (!await _unitOfWork.Portfolios.Query.AnyAsync(x => x.Id == request.PortfolioId, cancellationToken)) return result.AddPropertyError(nameof(request.PortfolioId), "Portfolio was not found.");
   if (!await _unitOfWork.AssetClasses.Query.AnyAsync(x => x.Id == request.AssetClassId, cancellationToken)) return result.AddPropertyError(nameof(request.AssetClassId), "Asset class was not found.");
   item.Name = request.Name;
   item.Ticker = request.Ticker;
   item.PortfolioId = request.PortfolioId;
   item.AssetClassId = request.AssetClassId;
   await _unitOfWork.SaveChangesAsync(cancellationToken);
   return result;
  }
 }
}


