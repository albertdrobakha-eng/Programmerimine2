using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
namespace KooliProjekt.Application.Features.Portfolios
{
 public class SavePortfolioCommandHandler : IRequestHandler<SavePortfolioCommand, OperationResult>
 {
  private readonly IUnitOfWork _unitOfWork;
  public SavePortfolioCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;
  public async Task<OperationResult> Handle(SavePortfolioCommand request, CancellationToken cancellationToken)
  {
   var result = new OperationResult();
   Portfolio item;
   if (request.Id == 0) { item = new Portfolio(); item.OwnerId = await _unitOfWork.Users.Query.Where(x => x.IsAdmin).Select(x => (int?)x.Id).FirstOrDefaultAsync(cancellationToken); _unitOfWork.Portfolios.Add(item); }
   else { item = await _unitOfWork.Portfolios.GetByIdAsync(request.Id, cancellationToken); if (item == null) return result.AddPropertyError(nameof(request.Id), "Portfolio was not found."); }
   item.Name = request.Name;
   await _unitOfWork.SaveChangesAsync(cancellationToken);
   return result;
  }
 }
}



