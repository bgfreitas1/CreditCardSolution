using CreditCard.Domain2.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CreditCard.Application2.DTOs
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
