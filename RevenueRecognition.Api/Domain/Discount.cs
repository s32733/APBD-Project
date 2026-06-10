namespace RevenueRecognition.Api.Domain;

public class Discount
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DiscountOffer Offer { get; set; }
    public decimal ValuePercent { get; set; }
    public DateTime ActiveFrom { get; set; }
    public DateTime ActiveTo { get; set; }
    public int ProductId { get; set; }
    public SoftwareProduct Product { get; set; } = null!;
}
