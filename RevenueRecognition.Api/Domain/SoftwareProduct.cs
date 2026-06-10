namespace RevenueRecognition.Api.Domain;

public class SoftwareProduct
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string CurrentVersion { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public decimal OneYearLicensePrice { get; set; }
    
    public List<Discount> Discounts { get; set; } = new();
}
