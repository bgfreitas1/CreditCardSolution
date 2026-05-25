namespace CreditCardSolution.API.CreditCard.Application.DTOs
{
    public class ProposalResponse
    {
        public bool Approved { get; set; }

        public required string Status { get; set; }

        public bool CardCreated { get; set; }

        public required List<string> BenefitsActivated { get; set; }
    }
}
