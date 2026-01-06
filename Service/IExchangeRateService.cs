namespace CurrencyConverterApi.Service
{
    public interface IExchangeRateService
    {
        decimal GetExchangeRate(string sourceCurrency, string targetCurrency);
    }
}
