namespace ST10291856EAPD7111FinalSub.Models.ApiDtos
{
    public class FinancialSummaryDto
    {
        public decimal TotalApprovedCost { get; set; }
        public decimal TotalPendingCost { get; set; }
        public decimal TotalCost { get; set; }
        public Dictionary<string, decimal> ExchangeRates { get; set; } = new();
    }
}