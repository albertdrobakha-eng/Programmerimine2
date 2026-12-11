using System.Collections.Generic;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Public
{
    public class MyPortfoliosQuery : IRequest<OperationResult<IReadOnlyList<PortfolioSummary>>>
    {
    }

    public class PortfolioSummary { public int Id { get; set; } public string Name { get; set; } public int AssetCount { get; set; } }
    public class MyPortfolioDetails { public int Id { get; set; } public string Name { get; set; } public List<PortfolioAssetSummary> Assets { get; set; } }
    public class PortfolioAssetSummary { public int Id { get; set; } public string Name { get; set; } public string Ticker { get; set; } public int AssetClassId { get; set; } public string AssetClass { get; set; } }
    public class PublicAssetClass { public int Id { get; set; } public string Name { get; set; } }
    public class MonthlyHistoryEntry { public int Id { get; set; } public int AssetId { get; set; } public string Asset { get; set; } public int Year { get; set; } public int Month { get; set; } public decimal Quantity { get; set; } public decimal Value { get; set; } public decimal Total { get; set; } }

    public class GetMyPortfolioQuery : IRequest<OperationResult<MyPortfolioDetails>> { public int Id { get; set; } }
    public class GetPublicAssetClassesQuery : IRequest<OperationResult<IReadOnlyList<PublicAssetClass>>> { }
    public class GetMyMonthlyHistoryQuery : IRequest<OperationResult<IReadOnlyList<MonthlyHistoryEntry>>> { }
    public class CreateMyPortfolioCommand : IRequest<OperationResult<int?>> { public string Name { get; set; } }
    public class RenameMyPortfolioCommand : IRequest<OperationResult<int?>> { public int Id { get; set; } public string Name { get; set; } }
    public class DeleteMyPortfolioCommand : IRequest<OperationResult<int?>> { public int Id { get; set; } }
    public class AddAssetToMyPortfolioCommand : IRequest<OperationResult<int?>> { public int PortfolioId { get; set; } public string Name { get; set; } public string Ticker { get; set; } public int AssetClassId { get; set; } }
    public class RemoveMyAssetCommand : IRequest<OperationResult<int?>> { public int Id { get; set; } }
    public class UpdateMyAssetCommand : IRequest<OperationResult<int?>> { public int Id { get; set; } public string Name { get; set; } public string Ticker { get; set; } public int AssetClassId { get; set; } }
    public class AddMyMonthlyValueCommand : IRequest<OperationResult<int?>> { public int AssetId { get; set; } public int Year { get; set; } public int Month { get; set; } public decimal Quantity { get; set; } public decimal Value { get; set; } }
    public class UpdateMyMonthlyValueCommand : IRequest<OperationResult<int?>> { public int Id { get; set; } public int Year { get; set; } public int Month { get; set; } public decimal Quantity { get; set; } public decimal Value { get; set; } }
    public class DeleteMyMonthlyValueCommand : IRequest<OperationResult<int?>> { public int Id { get; set; } }
}
