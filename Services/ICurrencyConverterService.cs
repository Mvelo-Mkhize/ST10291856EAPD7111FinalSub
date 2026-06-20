namespace ST10291856EAPD7111FinalSub.Services
{
    public interface ICurrencyConverterService
    {
        Task<decimal> ConvertCurrency(decimal amount, string fromCurrency, string toCurrency);
        Task<Dictionary<string, decimal>> GetExchangeRates(string baseCurrency = "USD");
    }
}