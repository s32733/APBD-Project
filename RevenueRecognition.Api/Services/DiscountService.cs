using Microsoft.EntityFrameworkCore;
using RevenueRecognition.Api.Data;
using RevenueRecognition.Api.Domain;

namespace RevenueRecognition.Api.Services;

public class DiscountService(AppDbContext db)
{
    public async Task<decimal> HighestDiscountPercentAsync(int productId, DiscountOffer offer, DateTime moment)
    {
        var date = moment.Date;

        var discounts = await db.Discounts
            .Where(d => d.ProductId == productId && d.Offer == offer)
            .ToListAsync();

        return discounts
            .Where(d => d.ActiveFrom.Date <= date && date <= d.ActiveTo.Date)
            .Select(d => d.ValuePercent)
            .DefaultIfEmpty(0m)
            .Max();
    }
}
