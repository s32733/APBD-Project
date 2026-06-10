using Microsoft.EntityFrameworkCore;
using RevenueRecognition.Api.Data;
using RevenueRecognition.Api.Domain;
using RevenueRecognition.Api.Models;
using RevenueRecognition.Api.Services;

namespace RevenueRecognition.Tests;

public class BusinessRuleTests
{
    [Fact]
    public async Task FullContractPaymentSignsContractAndAddsRevenue()
    {
        await using var db = CreateDb();
        var customer = AddIndividual(db);
        var product = AddProduct(db, "Accounting", 10000m);
        var clock = new FixedClock(new DateTime(2026, 6, 9));
        var contracts = NewContractService(db, clock);
        var revenue = NewRevenueService(db, contracts, clock);

        
        var contract = await contracts.CreateAsync(new CreateContractRequest(
            customer.Id,
            product.Id,
            "2026.1",
            new DateTime(2026, 6, 10),
            new DateTime(2026, 6, 15),
            0));

        await contracts.AcceptPaymentAsync(contract.Id, new ContractPaymentRequest(
            customer.Id,
            4000m,
            new DateTime(2026, 6, 10)));

        Assert.Equal(0m, (await revenue.CurrentAsync(null, "PLN")).Amount);

        var signed = await contracts.AcceptPaymentAsync(contract.Id, new ContractPaymentRequest(
            customer.Id,
            6000m,
            new DateTime(2026, 6, 15)));

        
        
        Assert.True(signed.IsSigned);
        Assert.Equal(10000m, (await revenue.CurrentAsync(null, "PLN")).Amount);
    }

    [Fact]
    public async Task LatePaymentCancelsContractAndRemovesPayments()
    {
        await using var db = CreateDb();
        var customer = AddIndividual(db);
        var product = AddProduct(db, "Education", 6000m);
        var contracts = NewContractService(db, new FixedClock(new DateTime(2026, 6, 9)));

        
        var contract = await contracts.CreateAsync(new CreateContractRequest(
            customer.Id,
            product.Id,
            "2026.1",
            new DateTime(2026, 6, 10),
            new DateTime(2026, 6, 15),
            0));

        await contracts.AcceptPaymentAsync(contract.Id, new ContractPaymentRequest(
            customer.Id,
            1000m,
            new DateTime(2026, 6, 12)));

        await Assert.ThrowsAsync<BusinessException>(() => contracts.AcceptPaymentAsync(
            contract.Id,
            new ContractPaymentRequest(customer.Id, 5000m, new DateTime(2026, 6, 16))));

        var cancelled = await db.Contracts
            .Include(c => c.Payments)
            .SingleAsync(c => c.Id == contract.Id);

        
        Assert.True(cancelled.IsCancelled);
        Assert.Empty(cancelled.Payments);
    }

    
    
    [Fact]
    public async Task ContractUsesHighestActiveDiscount()
    {
        await using var db = CreateDb();
        var customer = AddIndividual(db);
        var product = AddProduct(db, "Accounting", 10000m);
        AddDiscount(db, product.Id, 5m);
        AddDiscount(db, product.Id, 20m);
        var contracts = NewContractService(db, new FixedClock(new DateTime(2026, 6, 10)));

        
        var contract = await contracts.CreateAsync(new CreateContractRequest(
            customer.Id,
            product.Id,
            "2026.1",
            new DateTime(2026, 6, 10),
            new DateTime(2026, 6, 13),
            0));

        
        Assert.Equal(20m, contract.ProductDiscountPercent);
        Assert.Equal(8000m, contract.Price);
    }

    [Fact]
    public async Task DuplicateActiveContractIsBlocked()
    {
        await using var db = CreateDb();
        var customer = AddIndividual(db);
        var product = AddProduct(db, "Accounting", 10000m);
        var contracts = NewContractService(db, new FixedClock(new DateTime(2026, 6, 10)));

        
        await contracts.CreateAsync(new CreateContractRequest(
            customer.Id,
            product.Id,
            "2026.1",
            new DateTime(2026, 6, 10),
            new DateTime(2026, 6, 13),
            0));

        
        await Assert.ThrowsAsync<BusinessException>(() => contracts.CreateAsync(new CreateContractRequest(
            customer.Id,
            product.Id,
            "2026.1",
            new DateTime(2026, 6, 11),
            new DateTime(2026, 6, 14),
            0)));
    }

    
    [Fact]
    public async Task IndividualDeleteIsSoftDeleteAndHiddenFromList()
    {
        await using var db = CreateDb();
        var customers = new CustomerService(db);

        var individual = await customers.AddAsync(new CreateCustomerRequest(
            CustomerType.Individual,
            "Jan",
            "Kowalski",
            null,
            "Warsaw",
            "jan@example.com",
            "123456789",
            "11111111111",
            null));

        await customers.DeleteAsync(individual.Id);
        var deleted = await db.Customers.FindAsync(individual.Id);
        
        
        Assert.True(deleted!.IsDeleted);
        Assert.Equal("DELETED", deleted.FirstName);
        Assert.DoesNotContain(await customers.GetAsync(), c => c.Id == individual.Id);
    }
    
    

    [Fact]
    public async Task CompanyDeleteIsBlocked()
    {
        await using var db = CreateDb();
        var customers = new CustomerService(db);

        var company = await customers.AddAsync(new CreateCustomerRequest(
            CustomerType.Company,
            null,
            null,
            "XYZ Company",
            "Warsaw",
            "comp@example.com",
            "123456789",
            null,
            "2222222222"));

        
        await Assert.ThrowsAsync<BusinessException>(() => customers.DeleteAsync(company.Id));
    }

    private static AppDbContext CreateDb()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options);
    }

    
    private static Customer AddIndividual(AppDbContext db)
    {
        var customer = new Customer
        {
            Type = CustomerType.Individual,
            FirstName = "Anna",
            LastName = "Nowak",
            Address = "Warsaw",
            Email = "anna@example.com",
            PhoneNumber = "999999999",
            Pesel = "44444444444"
        };

        db.Customers.Add(customer);
        db.SaveChanges();
        return customer;
    }

    private static SoftwareProduct AddProduct(AppDbContext db, string name, decimal price)
    {
        var product = new SoftwareProduct
        {
            Name = name,
            Description = $"{name} system",
            CurrentVersion = "2026.1",
            Category = "Business",
            OneYearLicensePrice = price
        };

        db.SoftwareProducts.Add(product);
        db.SaveChanges();
        return product;
    }

    private static void AddDiscount(AppDbContext db, int productId, decimal percent)
    {
        db.Discounts.Add(new Discount
        {
            ProductId = productId,
            Name = $"{percent}% discount",
            Offer = DiscountOffer.SoftwareLicense,
            ValuePercent = percent,
            ActiveFrom = new DateTime(2026, 1, 1),
            ActiveTo = new DateTime(2026, 12, 31)
        });
        
        db.SaveChanges();
    }

    private static ContractService NewContractService(AppDbContext db, IClock clock)
    {
        return new ContractService(db, new DiscountService(db), clock);
    }

    private static RevenueService NewRevenueService(AppDbContext db, ContractService contracts, IClock clock)
    {
        return new RevenueService(db, contracts, new PlnOnlyCurrencyConverter(), clock);
    }

    private class FixedClock(DateTime today) : IClock
    {
        public DateTime Today { get; } = today.Date;
        public DateTime UtcNow { get; } = today.Date.AddHours(12);
    }

    private class PlnOnlyCurrencyConverter : ICurrencyConverter
    {
        public Task<decimal> ConvertFromPlnAsync(decimal amount, string currencyCode)
        {
            return Task.FromResult(amount);
        }
    }
}
