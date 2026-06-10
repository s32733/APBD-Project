namespace RevenueRecognition.Api.Domain;

public class Customer
{
    public int Id { get; set; }
    public CustomerType Type { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? CompanyName { get; set; }
    public string Address { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string? Pesel { get; set; }
    public string? KrsNumber { get; set; }
    public bool IsDeleted { get; set; }
    
    public List<Contract> Contracts { get; set; } = new();
}
