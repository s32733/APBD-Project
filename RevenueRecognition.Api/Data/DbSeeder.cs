using Microsoft.EntityFrameworkCore;
using RevenueRecognition.Api.Auth;
using RevenueRecognition.Api.Domain;

namespace RevenueRecognition.Api.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext db)
    {
        await EnsureEmployeeAsync(db, "admin", "admin123", "Admin");
        await EnsureEmployeeAsync(db, "user", "user123", "User");

        
        if (!await db.SoftwareProducts.AnyAsync())
        {
            var accounting = new SoftwareProduct
            {
                Name = "ABC Pro-A",
                Description = "Pro accounting system",
                CurrentVersion = "2026.1",
                Category = "Finance",
                OneYearLicensePrice = 10000m
            };

            var education = new SoftwareProduct
            {
                Name = "ABC Pro-E",
                Description = "Pro education system",
                CurrentVersion = "2026.2",
                Category = "Education",
                OneYearLicensePrice = 6000m
            };
            
            db.SoftwareProducts.AddRange(accounting, education);
            await db.SaveChangesAsync();

            
            
            db.Discounts.AddRange(
                new Discount
                {
                    Name = "5% Discount",
                    ProductId = accounting.Id,
                    Offer = DiscountOffer.SoftwareLicense,
                    ValuePercent = 5m,
                    ActiveFrom = new DateTime(2020, 1, 1),
                    ActiveTo = new DateTime(2030, 12, 31)
                },
                new Discount
                {
                    Name = "10% discount",
                    ProductId = accounting.Id,
                    Offer = DiscountOffer.SoftwareLicense,
                    ValuePercent = 10m,
                    ActiveFrom = new DateTime(2020, 1, 1),
                    ActiveTo = new DateTime(2030, 12, 31)
                });
        }

        await db.SaveChangesAsync();
    }

    private static async Task EnsureEmployeeAsync(AppDbContext db, string login, string password, string role)
    {
        var employee = await db.Employees.FirstOrDefaultAsync(e => e.Login == login);

        if (employee is null)
        {
            db.Employees.Add(new Employee { Login = login, PasswordHash = PasswordHasher.Hash(password), Role = role });
            return;
        }

        employee.Role = role;
        if (!PasswordHasher.Verify(password, employee.PasswordHash))
            employee.PasswordHash = PasswordHasher.Hash(password);
    }
}
