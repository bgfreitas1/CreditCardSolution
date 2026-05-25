using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CreditCard.Domain2.Entities
{
    public class Proposal
    {
        public Guid Id { get; protected set; }

        public string CustomerName { get; protected set; }

        public string CPF { get; protected set; }

        public decimal Income { get; protected set; }

        public decimal Investments { get; protected set; }

        public int AccountYears { get; protected set; }

        public Guid CardOfferId { get; protected set; }

        public CardOffer Offer { get; protected set; }

        public ProposalStatus Status { get; protected set; }

        public List<Benefit> Benefits { get; protected set; } = new();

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
