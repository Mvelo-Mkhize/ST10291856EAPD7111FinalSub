namespace ST10291856EAPD7111FinalSub.Models.ApiDtos
{
    public class ServiceRequestDto
    {
        public int ServiceRequestId { get; set; }
        public int ContractId { get; set; }
        public string ContractReference { get; set; } = string.Empty;
        public string ClientName { get; set; } = string.Empty;
        public string RequestType { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Cost { get; set; }
        public string Currency { get; set; } = "USD";
        public decimal? CostInZAR { get; set; }
        public string Priority { get; set; } = string.Empty;
        public string? SpecialInstructions { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime RequestDate { get; set; }
        public bool IsContractValid { get; set; }
    }
}