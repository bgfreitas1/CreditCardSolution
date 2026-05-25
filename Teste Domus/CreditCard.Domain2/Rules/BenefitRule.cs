using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CreditCard.Domain2.Rules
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
