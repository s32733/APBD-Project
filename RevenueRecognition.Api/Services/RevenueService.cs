using Microsoft.EntityFrameworkCore;
using RevenueRecognition.Api.Data;
using RevenueRecognition.Api.Models;

namespace RevenueRecognition.Api.Services;

public class RevenueService(AppDbContext db, ContractService contracts, ICurrencyConverter currency, IClock clock)
{
    public async Task<RevenueResponse> CurrentAsync(int? productId, string? targetCurrency)
    {
        await contracts.ExpireLateContractsAsync();
        await EnsureProductExistsAsync(productId);

        var signedContracts = await db.Contracts
            .Where(c => c.IsSigned && !c.IsCancelled)
            .ToListAsync();

        
        var contractRevenue = signedContracts
            .Where(c => productId == null || c.ProductId == productId)
            .Sum(c => c.Price);

        return await ConvertAsync(contractRevenue, targetCurrency);
    }

    public async Task<RevenueResponse> PredictedAsync(int? productId, DateTime? untilDate, string? targetCurrency)
    {
        await contracts.ExpireLateContractsAsync();
        await EnsureProductExistsAsync(productId);

        var horizon = untilDate?.Date ?? clock.Today.AddYears(1);
        if (horizon <= clock.Today) throw new BusinessException("Prediction date must be in the future.");

        
        var signedContracts = await db.Contracts
            .Where(c => c.IsSigned && !c.IsCancelled)
            .ToListAsync();

        var activeUnsignedContracts = await db.Contracts
            .Where(c => !c.IsSigned &&
                        !c.IsCancelled &&
                        c.EndDate.Date >= clock.Today &&
                        c.EndDate.Date <= horizon)
            .ToListAsync();

        var predictedRevenue = signedContracts
            .Concat(activeUnsignedContracts)
            .Where(c => productId == null || c.ProductId == productId)
            .Sum(c => c.Price);

        
        return await ConvertAsync(predictedRevenue, targetCurrency);
    }

    
    private async Task<RevenueResponse> ConvertAsync(decimal plnAmount, string? targetCurrency)
    {
        var code = string.IsNullOrWhiteSpace(targetCurrency) ? "PLN" : targetCurrency.Trim().ToUpperInvariant();
        var converted = await currency.ConvertFromPlnAsync(Money.Round(plnAmount), code);
        return new RevenueResponse(Money.Round(converted), code);
    }
    
    

    private async Task EnsureProductExistsAsync(int? productId)
    {
        if (productId is null) return;

        var exists = await db.SoftwareProducts.AnyAsync(p => p.Id == productId.Value);
        if (!exists) throw new BusinessException("Software product not found.", StatusCodes.Status404NotFound);
    }
}
