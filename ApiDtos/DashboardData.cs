namespace ST10291856EAPD7111FinalSub.Models.ApiDtos
{
    public class DashboardData
    {
        public int TotalClients { get; set; }
        public int ActiveContracts { get; set; }
        public int ExpiredContracts { get; set; }
        public int PendingRequests { get; set; }
        public int ExpiringSoonCount { get; set; }
        public List<ContractDto> ExpiringContracts { get; set; } = new();
        public List<ServiceRequestDto> RecentRequests { get; set; } = new();
        public FinancialSummaryDto FinancialSummary { get; set; } = new();
    }
}