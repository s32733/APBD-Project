using Microsoft.EntityFrameworkCore;
using RevenueRecognition.Api.Domain;

namespace RevenueRecognition.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<SoftwareProduct> SoftwareProducts => Set<SoftwareProduct>();
    public DbSet<Discount> Discounts => Set<Discount>();
    public DbSet<Contract> Contracts => Set<Contract>();
    public DbSet<ContractPayment> ContractPayments => Set<ContractPayment>();
    public DbSet<Employee> Employees => Set<Employee>();
    

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Customer>(entity =>
        {
            entity.Property(c => c.FirstName).HasMaxLength(100);
            entity.Property(c => c.LastName).HasMaxLength(100);
            entity.Property(c => c.CompanyName).HasMaxLength(200);
            entity.Property(c => c.Address).HasMaxLength(300);
            entity.Property(c => c.Email).HasMaxLength(300);
            entity.Property(c => c.PhoneNumber).HasMaxLength(30);
            entity.Property(c => c.Pesel).HasMaxLength(11);
            entity.Property(c => c.KrsNumber).HasMaxLength(10);
        });

        modelBuilder.Entity<Customer>()
            .HasIndex(c => c.Pesel)
            .IsUnique();

        modelBuilder.Entity<Customer>()
            .HasIndex(c => c.KrsNumber)
            .IsUnique();

        modelBuilder.Entity<Employee>()
            .HasIndex(e => e.Login)
            .IsUnique();

        modelBuilder.Entity<SoftwareProduct>(entity =>
        {
            entity.Property(p => p.Name).HasMaxLength(100);
            entity.Property(p => p.Description).HasMaxLength(500);
            entity.Property(p => p.CurrentVersion).HasMaxLength(50);
            entity.Property(p => p.Category).HasMaxLength(100);
            entity.Property(p => p.OneYearLicensePrice).HasPrecision(18, 2);
        });

        modelBuilder.Entity<Discount>(entity =>
        {
            entity.Property(d => d.Name).HasMaxLength(100);
            entity.Property(d => d.ValuePercent).HasPrecision(5, 2);
        });

        modelBuilder.Entity<Contract>(entity =>
        {
            entity.Property(c => c.SoftwareVersion).HasMaxLength(50);
            entity.Property(c => c.Price).HasPrecision(18, 2);
        });

        modelBuilder.Entity<ContractPayment>()
            .Property(p => p.Amount)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.Property(e => e.Login).HasMaxLength(100);
            entity.Property(e => e.PasswordHash).HasMaxLength(128);
            entity.Property(e => e.Role).HasMaxLength(30);
        });
    }
}