using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.AssetClasses
{
    public class SaveAssetClassCommandHandler
        : IRequestHandler<SaveAssetClassCommand, OperationResult>
    {
        private readonly IUnitOfWork _unitOfWork;

        public SaveAssetClassCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<OperationResult> Handle(
            SaveAssetClassCommand request,
            CancellationToken cancellationToken)
        {
            var result = new OperationResult();
            AssetClass item;

            if (request.Id == 0)
            {
                item = new AssetClass();
                _unitOfWork.AssetClasses.Add(item);
            }
            else
            {
                item = await _unitOfWork.AssetClasses.GetByIdAsync(request.Id, cancellationToken);

                if (item == null)
                {
                    return result.AddPropertyError("Id", "Asset class was not found.");
                }
            }

            item.Name = request.Name;

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return result;
        }
    }
}


