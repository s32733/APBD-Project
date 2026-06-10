using Microsoft.EntityFrameworkCore;
using RevenueRecognition.Api.Data;
using RevenueRecognition.Api.Domain;
using RevenueRecognition.Api.Models;

namespace RevenueRecognition.Api.Services;

public class CustomerService(AppDbContext db)
{
    public async Task<List<Customer>> GetAsync()
    {
        return await db.Customers
            .Where(c => !c.IsDeleted)
            .OrderBy(c => c.Id)
            .ToListAsync();
    }

    
    public async Task<Customer> AddAsync(CreateCustomerRequest request)
    {
        Require(request.Address, nameof(request.Address));
        Require(request.Email, nameof(request.Email));
        Require(request.PhoneNumber, nameof(request.PhoneNumber));

        var customer = request.Type switch
        {
            CustomerType.Individual => await CreateIndividualAsync(request),
            CustomerType.Company => await CreateCompanyAsync(request),
            _ => throw new BusinessException("Unsupported customer type.")
        };

        
        db.Customers.Add(customer);
        await db.SaveChangesAsync();
        return customer;
    }

    public async Task<Customer> UpdateIndividualAsync(int id, UpdateIndividualCustomerRequest request)
    {
        var customer = await FindExistingAsync(id);
        if (customer.Type != CustomerType.Individual) throw new BusinessException("Customer is not an individual.");

        
        Require(request.FirstName, nameof(request.FirstName));
        Require(request.LastName, nameof(request.LastName));
        Require(request.Address, nameof(request.Address));
        Require(request.Email, nameof(request.Email));
        Require(request.PhoneNumber, nameof(request.PhoneNumber));

        customer.FirstName = request.FirstName;
        customer.LastName = request.LastName;
        customer.Address = request.Address;
        customer.Email = request.Email;
        customer.PhoneNumber = request.PhoneNumber;

        await db.SaveChangesAsync();
        return customer;
    }

    public async Task<Customer> UpdateCompanyAsync(int id, UpdateCompanyCustomerRequest request)
    {
        var customer = await FindExistingAsync(id);
        if (customer.Type != CustomerType.Company) throw new BusinessException("Customer is not a company.");

        
        Require(request.CompanyName, nameof(request.CompanyName));
        Require(request.Address, nameof(request.Address));
        Require(request.Email, nameof(request.Email));
        Require(request.PhoneNumber, nameof(request.PhoneNumber));

        customer.CompanyName = request.CompanyName;
        customer.Address = request.Address;
        customer.Email = request.Email;
        customer.PhoneNumber = request.PhoneNumber;

        await db.SaveChangesAsync();
        return customer;
    }
    
    

    public async Task DeleteAsync(int id)
    {
        var customer = await FindExistingAsync(id);
        if (customer.Type == CustomerType.Company) throw new BusinessException("Company customers cannot be deleted.");

        
        customer.FirstName = "DELETED";
        customer.LastName = "DELETED";
        customer.Address = "DELETED";
        customer.Email = "deleted@email";
        customer.PhoneNumber = "DELETED";
        customer.IsDeleted = true;

        await db.SaveChangesAsync();
    }

    private async Task<Customer> CreateIndividualAsync(CreateCustomerRequest request)
    {
        Require(request.FirstName, nameof(request.FirstName));
        Require(request.LastName, nameof(request.LastName));
        Require(request.Pesel, nameof(request.Pesel));

        
        if (await db.Customers.AnyAsync(c => c.Pesel == request.Pesel))
            throw new BusinessException("PESEL already exists.");

        
        return new Customer
        {
            Type = CustomerType.Individual,
            FirstName = request.FirstName,
            LastName = request.LastName,
            Address = request.Address,
            Email = request.Email,
            PhoneNumber = request.PhoneNumber,
            Pesel = request.Pesel
        };
    }

    
    private async Task<Customer> CreateCompanyAsync(CreateCustomerRequest request)
    {
        
        
        Require(request.CompanyName, nameof(request.CompanyName));
        Require(request.KrsNumber, nameof(request.KrsNumber));

        if (await db.Customers.AnyAsync(c => c.KrsNumber == request.KrsNumber))
            throw new BusinessException("KRS number already exists.");

        
        return new Customer
        {
            Type = CustomerType.Company,
            CompanyName = request.CompanyName,
            Address = request.Address,
            Email = request.Email,
            PhoneNumber = request.PhoneNumber,
            KrsNumber = request.KrsNumber
        };
    }

    
    private async Task<Customer> FindExistingAsync(int id)
    {
        var customer = await db.Customers.FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted);
        return customer ?? throw new BusinessException("Customer not found.", StatusCodes.Status404NotFound);
    }

    private static void Require(string? value, string field)
    {
        if (string.IsNullOrWhiteSpace(value)) throw new BusinessException($"{field} is required.");
    }
}