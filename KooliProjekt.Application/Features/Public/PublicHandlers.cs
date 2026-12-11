using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Public
{
    public abstract class PublicHandlerBase
    {
        protected readonly ApplicationDbContext Db;
        private readonly IUserProvider _userProvider;
        protected PublicHandlerBase(ApplicationDbContext db, IUserProvider userProvider) { Db = db; _userProvider = userProvider; }
        protected int? UserId => _userProvider.UserId();
    }

    public class MyPortfoliosQueryHandler : PublicHandlerBase, IRequestHandler<MyPortfoliosQuery, OperationResult<IReadOnlyList<PortfolioSummary>>>
    {
        public MyPortfoliosQueryHandler(ApplicationDbContext db, IUserProvider users) : base(db, users) { }
        public async Task<OperationResult<IReadOnlyList<PortfolioSummary>>> Handle(MyPortfoliosQuery request, CancellationToken ct)
        {
            var result = new OperationResult<IReadOnlyList<PortfolioSummary>>();
            if (UserId == null) return result.AddError("Sisselogitud kasutajat ei leitud.");
            result.Value = await Db.Portfolios.AsNoTracking().Where(x => x.OwnerId == UserId).OrderBy(x => x.Name)
                .Select(x => new PortfolioSummary { Id = x.Id, Name = x.Name, AssetCount = x.Assets.Count }).ToListAsync(ct);
            return result;
        }
    }

    public class GetMyPortfolioQueryHandler : PublicHandlerBase, IRequestHandler<GetMyPortfolioQuery, OperationResult<MyPortfolioDetails>>
    {
        public GetMyPortfolioQueryHandler(ApplicationDbContext db, IUserProvider users) : base(db, users) { }
        public async Task<OperationResult<MyPortfolioDetails>> Handle(GetMyPortfolioQuery request, CancellationToken ct)
        {
            var result = new OperationResult<MyPortfolioDetails>();
            if (UserId == null) return result.AddError("Sisselogitud kasutajat ei leitud.");
            result.Value = await Db.Portfolios.AsNoTracking().Where(x => x.Id == request.Id && x.OwnerId == UserId)
                .Select(x => new MyPortfolioDetails { Id = x.Id, Name = x.Name, Assets = x.Assets.OrderBy(a => a.Name).Select(a => new PortfolioAssetSummary { Id = a.Id, Name = a.Name, Ticker = a.Ticker, AssetClassId = a.AssetClassId, AssetClass = a.AssetClass.Name }).ToList() }).FirstOrDefaultAsync(ct);
            return result;
        }
    }

    public class GetPublicAssetClassesQueryHandler : PublicHandlerBase, IRequestHandler<GetPublicAssetClassesQuery, OperationResult<IReadOnlyList<PublicAssetClass>>>
    {
        public GetPublicAssetClassesQueryHandler(ApplicationDbContext db, IUserProvider users) : base(db, users) { }
        public async Task<OperationResult<IReadOnlyList<PublicAssetClass>>> Handle(GetPublicAssetClassesQuery request, CancellationToken ct)
        {
            var result = new OperationResult<IReadOnlyList<PublicAssetClass>>();
            if (UserId == null) return result.AddError("Sisselogitud kasutajat ei leitud.");
            result.Value = await Db.AssetClasses.AsNoTracking().OrderBy(x => x.Name).Select(x => new PublicAssetClass { Id = x.Id, Name = x.Name }).ToListAsync(ct);
            return result;
        }
    }

    public class GetMyMonthlyHistoryQueryHandler : PublicHandlerBase, IRequestHandler<GetMyMonthlyHistoryQuery, OperationResult<IReadOnlyList<MonthlyHistoryEntry>>>
    {
        public GetMyMonthlyHistoryQueryHandler(ApplicationDbContext db, IUserProvider users) : base(db, users) { }
        public async Task<OperationResult<IReadOnlyList<MonthlyHistoryEntry>>> Handle(GetMyMonthlyHistoryQuery request, CancellationToken ct)
        {
            var result = new OperationResult<IReadOnlyList<MonthlyHistoryEntry>>();
            if (UserId == null) return result.AddError("Sisselogitud kasutajat ei leitud.");
            result.Value = await Db.MonthlyValues.AsNoTracking().Where(x => x.Asset.Portfolio.OwnerId == UserId).OrderByDescending(x => x.Year).ThenByDescending(x => x.Month)
                .Select(x => new MonthlyHistoryEntry { Id = x.Id, AssetId = x.AssetId, Asset = x.Asset.Name, Year = x.Year, Month = x.Month, Quantity = x.Quantity, Value = x.Value, Total = x.Total }).ToListAsync(ct);
            return result;
        }
    }

    public class CreateMyPortfolioCommandHandler : PublicHandlerBase, IRequestHandler<CreateMyPortfolioCommand, OperationResult<int?>>, ITransactional
    {
        public CreateMyPortfolioCommandHandler(ApplicationDbContext db, IUserProvider users) : base(db, users) { }
        public async Task<OperationResult<int?>> Handle(CreateMyPortfolioCommand request, CancellationToken ct)
        {
            var result = new OperationResult<int?>();
            if (UserId == null) return result.AddError("Sisselogitud kasutajat ei leitud.");
            if (string.IsNullOrWhiteSpace(request?.Name) || request.Name.Trim().Length > 100) return result.AddPropertyError(nameof(request.Name), "Portfelli nimi on kohustuslik ja võib olla kuni 100 märki.");
            var item = new Portfolio { Name = request.Name.Trim(), OwnerId = UserId.Value };
            Db.Portfolios.Add(item); await Db.SaveChangesAsync(ct); result.Value = item.Id; return result;
        }
    }

    public class DeleteMyPortfolioCommandHandler : PublicHandlerBase, IRequestHandler<DeleteMyPortfolioCommand, OperationResult<int?>>, ITransactional
    {
        public DeleteMyPortfolioCommandHandler(ApplicationDbContext db, IUserProvider users) : base(db, users) { }
        public async Task<OperationResult<int?>> Handle(DeleteMyPortfolioCommand request, CancellationToken ct)
        {
            var result = new OperationResult<int?>();
            if (UserId == null) return result.AddError("Sisselogitud kasutajat ei leitud.");
            var item = await Db.Portfolios.SingleOrDefaultAsync(x => x.Id == request.Id && x.OwnerId == UserId, ct);
            if (item == null) return result.AddError("Sinu portfelli ei leitud.");
            Db.Portfolios.Remove(item); await Db.SaveChangesAsync(ct); result.Value = item.Id; return result;
        }
    }

    public class RenameMyPortfolioCommandHandler : PublicHandlerBase, IRequestHandler<RenameMyPortfolioCommand, OperationResult<int?>>, ITransactional
    {
        public RenameMyPortfolioCommandHandler(ApplicationDbContext db, IUserProvider users) : base(db, users) { }
        public async Task<OperationResult<int?>> Handle(RenameMyPortfolioCommand request, CancellationToken ct)
        {
            var result = new OperationResult<int?>();
            if (UserId == null) return result.AddError("Sisselogitud kasutajat ei leitud.");
            if (string.IsNullOrWhiteSpace(request?.Name) || request.Name.Trim().Length > 100) return result.AddPropertyError(nameof(request.Name), "Portfelli nimi on kohustuslik ja võib olla kuni 100 märki.");
            var item = await Db.Portfolios.SingleOrDefaultAsync(x => x.Id == request.Id && x.OwnerId == UserId, ct);
            if (item == null) return result.AddError("Sinu portfelli ei leitud.");
            item.Name = request.Name.Trim(); await Db.SaveChangesAsync(ct); result.Value = item.Id; return result;
        }
    }

    public class AddAssetToMyPortfolioCommandHandler : PublicHandlerBase, IRequestHandler<AddAssetToMyPortfolioCommand, OperationResult<int?>>, ITransactional
    {
        public AddAssetToMyPortfolioCommandHandler(ApplicationDbContext db, IUserProvider users) : base(db, users) { }
        public async Task<OperationResult<int?>> Handle(AddAssetToMyPortfolioCommand request, CancellationToken ct)
        {
            var result = new OperationResult<int?>();
            if (UserId == null) return result.AddError("Sisselogitud kasutajat ei leitud.");
            var portfolio = await Db.Portfolios.SingleOrDefaultAsync(x => x.Id == request.PortfolioId && x.OwnerId == UserId, ct);
            if (portfolio == null) return result.AddError("Sinu portfelli ei leitud.");
            if (string.IsNullOrWhiteSpace(request.Name) || request.Name.Trim().Length > 100) return result.AddPropertyError(nameof(request.Name), "Vara nimi on kohustuslik (kuni 100 märki).");
            if (string.IsNullOrWhiteSpace(request.Ticker) || request.Ticker.Trim().Length > 20) return result.AddPropertyError(nameof(request.Ticker), "Ticker on kohustuslik (kuni 20 märki).");
            if (!await Db.AssetClasses.AnyAsync(x => x.Id == request.AssetClassId, ct)) return result.AddPropertyError(nameof(request.AssetClassId), "Varaklassi ei leitud.");
            var ticker = request.Ticker.Trim().ToUpperInvariant();
            if (await Db.Assets.AnyAsync(x => x.PortfolioId == portfolio.Id && x.Ticker == ticker, ct)) return result.AddError("See ticker on juba portfellis olemas.");
            var item = new Asset { Name = request.Name.Trim(), Ticker = ticker, PortfolioId = portfolio.Id, AssetClassId = request.AssetClassId };
            Db.Assets.Add(item); await Db.SaveChangesAsync(ct); result.Value = item.Id; return result;
        }
    }

    public class RemoveMyAssetCommandHandler : PublicHandlerBase, IRequestHandler<RemoveMyAssetCommand, OperationResult<int?>>, ITransactional
    {
        public RemoveMyAssetCommandHandler(ApplicationDbContext db, IUserProvider users) : base(db, users) { }
        public async Task<OperationResult<int?>> Handle(RemoveMyAssetCommand request, CancellationToken ct)
        {
            var result = new OperationResult<int?>();
            if (UserId == null) return result.AddError("Sisselogitud kasutajat ei leitud.");
            var item = await Db.Assets.SingleOrDefaultAsync(x => x.Id == request.Id && x.Portfolio.OwnerId == UserId, ct);
            if (item == null) return result.AddError("Sinu portfellist vara ei leitud.");
            Db.Assets.Remove(item); await Db.SaveChangesAsync(ct); result.Value = item.Id; return result;
        }
    }

    public class UpdateMyAssetCommandHandler : PublicHandlerBase, IRequestHandler<UpdateMyAssetCommand, OperationResult<int?>>, ITransactional
    {
        public UpdateMyAssetCommandHandler(ApplicationDbContext db, IUserProvider users) : base(db, users) { }
        public async Task<OperationResult<int?>> Handle(UpdateMyAssetCommand request, CancellationToken ct)
        {
            var result = new OperationResult<int?>();
            if (UserId == null) return result.AddError("Sisselogitud kasutajat ei leitud.");
            var item = await Db.Assets.SingleOrDefaultAsync(x => x.Id == request.Id && x.Portfolio.OwnerId == UserId, ct);
            if (item == null) return result.AddError("Sinu portfellist vara ei leitud.");
            if (string.IsNullOrWhiteSpace(request.Name) || request.Name.Trim().Length > 100) return result.AddPropertyError(nameof(request.Name), "Vara nimi on kohustuslik (kuni 100 märki).");
            if (string.IsNullOrWhiteSpace(request.Ticker) || request.Ticker.Trim().Length > 20) return result.AddPropertyError(nameof(request.Ticker), "Ticker on kohustuslik (kuni 20 märki).");
            if (!await Db.AssetClasses.AnyAsync(x => x.Id == request.AssetClassId, ct)) return result.AddPropertyError(nameof(request.AssetClassId), "Varaklassi ei leitud.");
            var ticker = request.Ticker.Trim().ToUpperInvariant();
            if (await Db.Assets.AnyAsync(x => x.Id != item.Id && x.PortfolioId == item.PortfolioId && x.Ticker == ticker, ct)) return result.AddError("See ticker on juba portfellis olemas.");
            item.Name = request.Name.Trim(); item.Ticker = ticker; item.AssetClassId = request.AssetClassId;
            await Db.SaveChangesAsync(ct); result.Value = item.Id; return result;
        }
    }

    public class AddMyMonthlyValueCommandHandler : PublicHandlerBase, IRequestHandler<AddMyMonthlyValueCommand, OperationResult<int?>>, ITransactional
    {
        public AddMyMonthlyValueCommandHandler(ApplicationDbContext db, IUserProvider users) : base(db, users) { }
        public async Task<OperationResult<int?>> Handle(AddMyMonthlyValueCommand request, CancellationToken ct)
        {
            var result = new OperationResult<int?>();
            if (UserId == null) return result.AddError("Sisselogitud kasutajat ei leitud.");
            if (request.Year < 1 || request.Year > 9999 || request.Month < 1 || request.Month > 12 || request.Quantity < 0 || request.Value < 0) return result.AddError("Kontrolli aastat, kuud, kogust ja väärtust.");
            var asset = await Db.Assets.SingleOrDefaultAsync(x => x.Id == request.AssetId && x.Portfolio.OwnerId == UserId, ct);
            if (asset == null) return result.AddError("Sinu portfellist vara ei leitud.");
            if (await Db.MonthlyValues.AnyAsync(x => x.AssetId == asset.Id && x.Year == request.Year && x.Month == request.Month, ct)) return result.AddError("Selle vara kuu väärtus on juba sisestatud.");
            var item = new MonthlyValue { AssetId = asset.Id, Year = request.Year, Month = request.Month, Quantity = request.Quantity, Value = request.Value, Total = Math.Round(request.Quantity * request.Value, 2) };
            Db.MonthlyValues.Add(item); await Db.SaveChangesAsync(ct); result.Value = item.Id; return result;
        }
    }

    public class UpdateMyMonthlyValueCommandHandler : PublicHandlerBase, IRequestHandler<UpdateMyMonthlyValueCommand, OperationResult<int?>>, ITransactional
    {
        public UpdateMyMonthlyValueCommandHandler(ApplicationDbContext db, IUserProvider users) : base(db, users) { }
        public async Task<OperationResult<int?>> Handle(UpdateMyMonthlyValueCommand request, CancellationToken ct)
        {
            var result = new OperationResult<int?>();
            if (UserId == null) return result.AddError("Sisselogitud kasutajat ei leitud.");
            if (request.Year < 1 || request.Year > 9999 || request.Month < 1 || request.Month > 12 || request.Quantity < 0 || request.Value < 0) return result.AddError("Kontrolli aastat, kuud, kogust ja väärtust.");
            var item = await Db.MonthlyValues.SingleOrDefaultAsync(x => x.Id == request.Id && x.Asset.Portfolio.OwnerId == UserId, ct);
            if (item == null) return result.AddError("Sinu portfelli kuuväärtust ei leitud.");
            if (await Db.MonthlyValues.AnyAsync(x => x.Id != item.Id && x.AssetId == item.AssetId && x.Year == request.Year && x.Month == request.Month, ct)) return result.AddError("Selle vara kuu väärtus on juba sisestatud.");
            item.Year = request.Year; item.Month = request.Month; item.Quantity = request.Quantity; item.Value = request.Value;
            item.Total = Math.Round(request.Quantity * request.Value, 2);
            await Db.SaveChangesAsync(ct); result.Value = item.Id; return result;
        }
    }

    public class DeleteMyMonthlyValueCommandHandler : PublicHandlerBase, IRequestHandler<DeleteMyMonthlyValueCommand, OperationResult<int?>>, ITransactional
    {
        public DeleteMyMonthlyValueCommandHandler(ApplicationDbContext db, IUserProvider users) : base(db, users) { }
        public async Task<OperationResult<int?>> Handle(DeleteMyMonthlyValueCommand request, CancellationToken ct)
        {
            var result = new OperationResult<int?>();
            if (UserId == null) return result.AddError("Sisselogitud kasutajat ei leitud.");
            var item = await Db.MonthlyValues.SingleOrDefaultAsync(x => x.Id == request.Id && x.Asset.Portfolio.OwnerId == UserId, ct);
            if (item == null) return result.AddError("Sinu portfelli kuuväärtust ei leitud.");
            Db.MonthlyValues.Remove(item); await Db.SaveChangesAsync(ct); result.Value = item.Id; return result;
        }
    }
}
