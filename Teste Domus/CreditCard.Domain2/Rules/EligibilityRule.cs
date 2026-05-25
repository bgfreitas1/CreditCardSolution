using CreditCard.Domain2.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CreditCard.Domain2.Rules
{
    public static class EligibilityRule
    {
        public static bool ValidateOffer(CardOffer offer, decimal income, decimal investments, int accountYears)
        {
            return offer switch
            {
                CardOffer.OfferA => income > 1000,

                CardOffer.OfferB => income > 15000 && investments > 5000,

                CardOffer.OfferC => income > 50000 && accountYears > 2,

                _ => false
            };
        }
    }
}
