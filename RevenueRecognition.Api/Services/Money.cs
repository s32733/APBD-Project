namespace RevenueRecognition.Api.Services;

public static class Money
{
    public static decimal Round(decimal value)
    {
        return decimal.Round(value, 2, MidpointRounding.AwayFromZero);
    }

    public static decimal ApplyPercentDiscount(decimal amount, decimal percent)
    {
        return Round(amount * (100m - percent) / 100m);
    }

    public static bool HasValidPlnPrecision(decimal amount)
    {
        return Round(amount) == amount;
    }
}
