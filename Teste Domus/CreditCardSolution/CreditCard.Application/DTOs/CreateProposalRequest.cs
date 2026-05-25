using CreditCardSolution.API.CreditCard.Domain.Enums;

namespace CreditCardSolution.API.CreditCard.Application.DTOs
{
    public class CreateProposalRequest
    {
        public required string CustomerName { get; set; }

        public required string CPF { get; set; }

        public required decimal Income { get; set; }

        public decimal Investments { get; set; }

        public int AccountYears { get; set; }

        public CardOffer Offer { get; set; }

        public required List<BenefitType> Benefits { get; set; }
    }
}
