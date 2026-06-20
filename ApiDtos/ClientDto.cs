namespace ST10291856EAPD7111FinalSub.Models.ApiDtos
{
    public class ClientDto
    {
        public int ClientId { get; set; }
        public string CompanyName { get; set; } = string.Empty;
        public string ContactPerson { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Region { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public int ContractCount { get; set; }      
    }
}