using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
namespace KooliProjekt.Application.Features.Portfolios
{
 public class DeletePortfolioCommandHandler : IRequestHandler<DeletePortfolioCommand, OperationResult>
 {
  private readonly IUnitOfWork _unitOfWork;
  public DeletePortfolioCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;
  public async Task<OperationResult> Handle(DeletePortfolioCommand request, CancellationToken cancellationToken)
  {
   var result = new OperationResult();
   var item = await _unitOfWork.Portfolios.GetByIdAsync(request.Id, cancellationToken);
   if (item == null) return result.AddPropertyError(nameof(request.Id), "Portfolio was not found.");
   if (await _unitOfWork.Assets.Query.AnyAsync(x => x.PortfolioId == request.Id, cancellationToken)) return result.AddPropertyError(nameof(request.Id), "Portfolio still contains assets.");
   _unitOfWork.Portfolios.Remove(item);
   await _unitOfWork.SaveChangesAsync(cancellationToken);
   return result;
  }
 }
}


