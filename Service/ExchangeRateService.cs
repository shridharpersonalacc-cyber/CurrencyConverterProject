using CurrencyConverterApi.Model;
using System.Text.Json;

namespace CurrencyConverterApi.Service
{
    public class ExchangeRateService : IExchangeRateService
    {
        private readonly Dictionary<string, decimal> _rates;

        private static readonly HashSet<string> SupportedCurrencies =
            new() { "USD", "INR", "EUR" };

        public ExchangeRateService()
        {
            var json = File.ReadAllText("exchangeRates.json");
            _rates = JsonSerializer.Deserialize<Dictionary<string, decimal>>(json)!;
        }

        public decimal GetExchangeRate(string sourceCurrency, string targetCurrency)
        {
            sourceCurrency = sourceCurrency.ToUpper();
            targetCurrency = targetCurrency.ToUpper();

            if (!SupportedCurrencies.Contains(sourceCurrency))
                throw new ArgumentException($"Currency {sourceCurrency} is not supported");

            if (!SupportedCurrencies.Contains(targetCurrency))
                throw new ArgumentException($"Currency {targetCurrency} is not supported");

            if (sourceCurrency == targetCurrency)
                return 1;

            var key = $"{sourceCurrency}_TO_{targetCurrency}";

            // 1️⃣ Environment variable override
            var envRate = Environment.GetEnvironmentVariable(key);
            if (!string.IsNullOrEmpty(envRate) && decimal.TryParse(envRate, out var rate))
            {
                return rate;
            }

            // 2️⃣ JSON fallback
            if (_rates.TryGetValue(key, out rate))
            {
                return rate;
            }

            throw new KeyNotFoundException($"Exchange rate not found for {key}");
        }
    }
}
