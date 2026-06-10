using Microsoft.EntityFrameworkCore;
using RevenueRecognition.Api.Data;
using RevenueRecognition.Api.Domain;
using RevenueRecognition.Api.Models;

namespace RevenueRecognition.Api.Services;

public class ContractService(AppDbContext db, DiscountService discounts, IClock clock)
{
    public async Task<List<Contract>> GetAsync()
    {
        await ExpireLateContractsAsync();

        return await db.Contracts
            .Include(c => c.Payments)
            .OrderBy(c => c.Id)
            .ToListAsync();
    }
    

    public async Task<Contract> CreateAsync(CreateContractRequest request)
    {
        var start = request.StartDate.Date;
        var end = request.EndDate.Date;
        var durationDays = (end - start).Days;

        if (durationDays is < 3 or > 30)
            throw new BusinessException("Contract time range must be at least 3 days and at most 30 days.");

        if (request.AdditionalSupportYears is < 0 or > 3)
            throw new BusinessException("Additional support must be 0, 1, 2, or 3 years.");

        var customer = await db.Customers.FirstOrDefaultAsync(c => c.Id == request.CustomerId && !c.IsDeleted)
                       ?? throw new BusinessException("Customer not found.", StatusCodes.Status404NotFound);

        var product = await db.SoftwareProducts.FindAsync(request.ProductId)
                      ?? throw new BusinessException("Software product not found.", StatusCodes.Status404NotFound);

        
        await EnsureNoActiveAccessAsync(customer.Id, product.Id, clock.Today);

        var productDiscount =
            await discounts.HighestDiscountPercentAsync(product.Id, DiscountOffer.SoftwareLicense, clock.Today);
        var returningCustomer = await IsReturningCustomerAsync(customer.Id);
        var basePrice = product.OneYearLicensePrice + request.AdditionalSupportYears * 1000m;
        var price = Money.ApplyPercentDiscount(basePrice, productDiscount);

        
        if (returningCustomer) price = Money.ApplyPercentDiscount(price, 5m);

        var contract = new Contract
        {
            CustomerId = customer.Id,
            ProductId = product.Id,
            SoftwareVersion = string.IsNullOrWhiteSpace(request.SoftwareVersion)
                ? product.CurrentVersion
                : request.SoftwareVersion,
            CreatedAt = clock.UtcNow,
            StartDate = start,
            EndDate = end,
            AdditionalSupportYears = request.AdditionalSupportYears,
            Price = price,
            ProductDiscountPercent = productDiscount,
            ReturningCustomerDiscountApplied = returningCustomer
        };

        db.Contracts.Add(contract);
        await db.SaveChangesAsync();
        return contract;
    }

    
    public async Task<Contract> AcceptPaymentAsync(int contractId, ContractPaymentRequest request)
    {
        var contract = await db.Contracts
                           .Include(c => c.Payments)
                           .FirstOrDefaultAsync(c => c.Id == contractId)
                       ?? throw new BusinessException("Contract not found.", StatusCodes.Status404NotFound);

        if (contract.CustomerId != request.CustomerId)
            throw new BusinessException("Payment customer does not match the contract customer.");

        if (contract.IsCancelled) throw new BusinessException("Contract is inactive.");

        if (contract.IsSigned) throw new BusinessException("Contract is already fully paid and signed.");

        if (request.Amount <= 0m) throw new BusinessException("Payment amount must be greater than zero.");

        if (!Money.HasValidPlnPrecision(request.Amount))
            throw new BusinessException("Payment amount must have at most two decimal places.");

        
        var amount = request.Amount;

        var paidAt = request.PaidAt.Date;
        if (paidAt < contract.StartDate.Date)
            throw new BusinessException("Payment before the contract start date is rejected.");

        if (paidAt > contract.EndDate.Date)
        {
            db.ContractPayments.RemoveRange(contract.Payments);
            contract.Payments.Clear();
            contract.IsCancelled = true;
            contract.CancelledAt = clock.UtcNow;
            await db.SaveChangesAsync();
            throw new BusinessException(
                "Payment after the contract end date is rejected. Previous payments are returned.");
        }
        

        var currentTotal = contract.Payments.Sum(p => p.Amount);
        var totalAfterPayment = Money.Round(currentTotal + amount);

        if (totalAfterPayment > contract.Price)
            throw new BusinessException("Contract payment total cannot exceed the contract price.");

        contract.Payments.Add(new ContractPayment
        {
            CustomerId = request.CustomerId,
            Amount = amount,
            PaidAt = paidAt
        });

        if (totalAfterPayment == contract.Price)
        {
            contract.IsSigned = true;
            contract.SignedAt = paidAt;
            contract.UpdatesUntil = paidAt.AddYears(1 + contract.AdditionalSupportYears);
        }
        

        await db.SaveChangesAsync();
        return contract;
    }

    public async Task DeleteAsync(int contractId)
    {
        var contract = await db.Contracts
                           .Include(c => c.Payments)
                           .FirstOrDefaultAsync(c => c.Id == contractId)
                       ?? throw new BusinessException("Contract not found.", StatusCodes.Status404NotFound);

        if (contract.IsSigned)
            throw new BusinessException("Signed contracts cannot be deleted because they are recognized revenue.");

        db.ContractPayments.RemoveRange(contract.Payments);
        db.Contracts.Remove(contract);
        await db.SaveChangesAsync();
    }

    public async Task ExpireLateContractsAsync()
    {
        var today = clock.Today;
        var expiredContracts = await db.Contracts
            .Where(c => !c.IsSigned && !c.IsCancelled && c.EndDate < today)
            .ToListAsync();

        foreach (var contract in expiredContracts)
        {
            contract.IsCancelled = true;
            contract.CancelledAt = clock.UtcNow;
        }

        if (expiredContracts.Count > 0) await db.SaveChangesAsync();
    }
    

    private async Task EnsureNoActiveAccessAsync(int customerId, int productId, DateTime date)
    {
        var contracts = await db.Contracts
            .Where(c => c.CustomerId == customerId && c.ProductId == productId && !c.IsCancelled)
            .ToListAsync();

        var hasActiveContract = contracts.Any(c =>
            (!c.IsSigned && c.EndDate.Date >= date.Date) ||
            (c.IsSigned && c.UpdatesUntil.HasValue && c.UpdatesUntil.Value.Date >= date.Date));

        if (hasActiveContract) throw new BusinessException("Customer already has an active contract for this product.");
    }

    
    private async Task<bool> IsReturningCustomerAsync(int customerId)
    {
        var hasSignedContract =
            await db.Contracts.AnyAsync(c => c.CustomerId == customerId && c.IsSigned && !c.IsCancelled);
        return hasSignedContract;
    }
}
