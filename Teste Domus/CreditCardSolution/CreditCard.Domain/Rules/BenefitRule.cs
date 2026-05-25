using CreditCardSolution.API.CreditCard.Domain.Enums;

namespace CreditCardSolution.API.CreditCard.Domain.Rules
{
    public class BenefitRule
    {
        public static bool IsBenefitAllowed(CardOffer offer, BenefitType benefit, List<BenefitType> selectedBenefits)
        {
            // Cashback e pontos não podem coexistir
            if (selectedBenefits.Contains(BenefitType.Cashback) && selectedBenefits.Contains(BenefitType.Points))
            {
                return false;
            }

            return benefit switch
            {
                BenefitType.TravelInsurance => offer == CardOffer.OfferC,

                BenefitType.VipLounge => offer == CardOffer.OfferB || offer == CardOffer.OfferC,

                _ => true
            };
        }
    }
}
