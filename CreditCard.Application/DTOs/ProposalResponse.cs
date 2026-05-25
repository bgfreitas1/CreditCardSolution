namespace CreditCard.Application.DTOs
{
    public class ProposalResponse
    {
        public bool Approved { get; set; }

        public string Status { get; set; }

        public bool CardCreated { get; set; }

        public List<string> BenefitsActivated { get; set; }
    }
}
