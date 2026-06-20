namespace ST10291856EAPD7111FinalSub.Models.ApiDtos
{
    public class CurrencyConversionResponseDto
    {
        public decimal OriginalAmount { get; set; }
        public string FromCurrency { get; set; } = string.Empty;
        public decimal ConvertedAmount { get; set; }
        public string ToCurrency { get; set; } = string.Empty;
        public decimal ExchangeRate { get; set; }
        public DateTime Timestamp { get; set; }
    }
}