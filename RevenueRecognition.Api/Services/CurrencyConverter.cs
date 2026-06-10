using System.Net;
using System.Text.Json.Serialization;

namespace RevenueRecognition.Api.Services;

public interface ICurrencyConverter
{
    Task<decimal> ConvertFromPlnAsync(decimal amount, string currencyCode);
}

public class NbpCurrencyConverter(HttpClient httpClient) : ICurrencyConverter
{
    public async Task<decimal> ConvertFromPlnAsync(decimal amount, string currencyCode)
    {
        var code = currencyCode.Trim().ToUpperInvariant();

        
        if (code == "PLN") return Money.Round(amount);

        if (code.Length != 3 || !code.All(char.IsLetter))
            throw new BusinessException("Currency code must contain exactly 3 letters.");

        
        var response = await httpClient.GetAsync(
            $"https://api.nbp.pl/api/exchangerates/rates/a/{code}/?format=json");

        if (response.StatusCode == HttpStatusCode.NotFound) throw new BusinessException("Unsupported currency code.");

        if (!response.IsSuccessStatusCode)
            throw new BusinessException("Currency service is unavailable.", StatusCodes.Status502BadGateway);

        
        var rate = await response.Content.ReadFromJsonAsync<NbpRateResponse>();

        var mid = rate?.Rates.FirstOrDefault()?.Mid;
        if (mid is null or <= 0m)
            throw new BusinessException("Currency rate not found.", StatusCodes.Status502BadGateway);

        return Money.Round(amount / mid.Value);
    }

    
    private class NbpRateResponse
    {
        [JsonPropertyName("rates")] public List<NbpRate> Rates { get; set; } = new();
    }

    private class NbpRate
    {
        [JsonPropertyName("mid")] public decimal Mid { get; set; }
    }
}
