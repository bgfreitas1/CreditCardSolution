using CreditCard.Domain.Enums;

namespace CreditCard.Domain.Rules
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
