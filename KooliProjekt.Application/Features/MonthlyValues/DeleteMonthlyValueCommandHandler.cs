using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
namespace KooliProjekt.Application.Features.MonthlyValues
{
 public class DeleteMonthlyValueCommandHandler : IRequestHandler<DeleteMonthlyValueCommand, OperationResult>
 {
  private readonly IUnitOfWork _unitOfWork;
  public DeleteMonthlyValueCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;
  public async Task<OperationResult> Handle(DeleteMonthlyValueCommand request, CancellationToken cancellationToken)
  {
   var result = new OperationResult();
   var item = await _unitOfWork.MonthlyValues.GetByIdAsync(request.Id, cancellationToken);
   if (item == null) return result.AddPropertyError(nameof(request.Id), "MonthlyValue was not found.");
   
   _unitOfWork.MonthlyValues.Remove(item);
   await _unitOfWork.SaveChangesAsync(cancellationToken);
   return result;
  }
 }
}


