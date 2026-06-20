namespace ST10291856EAPD7111FinalSub.Models.ApiDtos
{
    public class ContractDto
    {
        public int ContractId { get; set; }
        public string ContractReference { get; set; } = string.Empty;
        public int ClientId { get; set; }
        public string ClientName { get; set; } = string.Empty;
        public string ClientEmail { get; set; } = string.Empty;
        public string ClientRegion { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string ServiceLevel { get; set; } = string.Empty;
        public decimal ContractValue { get; set; }
        public string Currency { get; set; } = "USD";
        public string? SpecialTerms { get; set; }
        public string Status { get; set; } = string.Empty;
        public string? SignedAgreementPath { get; set; }
        public DateTime CreatedAt { get; set; }
        public int DaysUntilExpiry { get; set; }
        public bool IsActive { get; set; }
    }
}