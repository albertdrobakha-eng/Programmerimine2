using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
namespace KooliProjekt.Application.Features.MonthlyValues
{
 public class SaveMonthlyValueCommandHandler : IRequestHandler<SaveMonthlyValueCommand, OperationResult>
 {
  private readonly IUnitOfWork _unitOfWork;
  public SaveMonthlyValueCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;
  public async Task<OperationResult> Handle(SaveMonthlyValueCommand request, CancellationToken cancellationToken)
  {
   var result = new OperationResult();
   MonthlyValue item;
   if (request.Id == 0) { item = new MonthlyValue(); _unitOfWork.MonthlyValues.Add(item); }
   else { item = await _unitOfWork.MonthlyValues.GetByIdAsync(request.Id, cancellationToken); if (item == null) return result.AddPropertyError(nameof(request.Id), "MonthlyValue was not found."); }
   if (!await _unitOfWork.Assets.Query.AnyAsync(x => x.Id == request.AssetId, cancellationToken)) return result.AddPropertyError(nameof(request.AssetId), "Asset was not found.");
   item.AssetId = request.AssetId;
   item.Year = request.Year;
   item.Month = request.Month;
   item.Quantity = request.Quantity;
   item.Value = request.Value;
   item.Total = request.Total;
   await _unitOfWork.SaveChangesAsync(cancellationToken);
   return result;
  }
 }
}


