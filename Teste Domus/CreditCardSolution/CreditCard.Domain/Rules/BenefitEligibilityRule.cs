using CreditCardSolution.API.CreditCard.Domain.Enums;

namespace CreditCardSolution.API.CreditCard.Domain.Rules;

public static class BenefitEligibilityRule
{
    public static bool IsEligible(CardOffer offer, BenefitType benefit)
    {
        return benefit switch
        {
            BenefitType.TravelInsurance => offer == CardOffer.OfferC,

            BenefitType.VipLounge => offer == CardOffer.OfferB || offer == CardOffer.OfferC,

            _ => true
        };
    }

    public static bool HasConflict(List<BenefitType> benefits)
    {
        return benefits.Contains(BenefitType.Cashback) && benefits.Contains(BenefitType.Points);
    }
}
