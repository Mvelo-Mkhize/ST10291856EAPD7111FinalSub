using ST10291856EAPD7111FinalSub.Models.Entities;

namespace ST10291856EAPD7111FinalSub.Services
{
    public interface IContractValidationService
    {
        Task<bool> IsContractValidForServiceRequest(int contractId);
        Task<List<Contract>> GetExpiringContracts(int daysThreshold = 30);
        Task<List<Contract>> GetExpiredContracts();
        Task<Contract> ValidateAndGetContract(int contractId);
    }
}