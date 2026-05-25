using CreditCardSolution.API.CreditCard.Domain.Enums;

namespace CreditCardSolution.API.CreditCard.Domain.Entities
{
    public class Proposal
    {
        public Guid Id { get; private set; }

        public string CustomerName { get; private set; }

        public string CPF { get; private set; }

        public decimal Income { get; private set; }

        public decimal Investments { get; private set; }

        public int AccountYears { get; private set; }

        public Guid CardOfferId { get; private set; }

        public CardOffer Offer { get; private set; }

        public ProposalStatus Status { get; private set; }

        public List<Benefit> Benefits { get; private set; } = new();

        private Proposal()
        {
        }

        public Proposal(string customerName, string cpf, decimal income, decimal investments, int accountYears, CardOffer offer)
        {
            Id = Guid.NewGuid();
            CustomerName = customerName;
            CPF = cpf;
            Income = income;
            Investments = investments;
            AccountYears = accountYears;
            Offer = offer;

            Status = ProposalStatus.Pending;
        }

        public void Approve() => Status = ProposalStatus.Approved;

        public void Reject() => Status = ProposalStatus.Rejected;

        public void AddBenefit(Benefit benefit) => Benefits.Add(benefit);
    }
}
