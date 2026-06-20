namespace ST10291856EAPD7111FinalSub.Models.ApiDtos
{
    public class CurrencyConversionRequestDto
    {
        public decimal Amount { get; set; }
        public string FromCurrency { get; set; } = "USD";
        public string ToCurrency { get; set; } = "EUR";
    }
}