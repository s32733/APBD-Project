namespace RevenueRecognition.Api.Domain;

public class Contract
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;
    public int ProductId { get; set; }
    public SoftwareProduct Product { get; set; } = null!;
    public string SoftwareVersion { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int AdditionalSupportYears { get; set; }
    public DateTime? UpdatesUntil { get; set; }
    public decimal Price { get; set; }
    public decimal ProductDiscountPercent { get; set; }
    public bool ReturningCustomerDiscountApplied { get; set; }
    public bool IsSigned { get; set; }
    public DateTime? SignedAt { get; set; }
    public bool IsCancelled { get; set; }
    public DateTime? CancelledAt { get; set; }
    
    public List<ContractPayment> Payments { get; set; } = new();
}
