using System.Text.Json.Serialization;

namespace CreditCardSolution.API.CreditCard.Domain.Enums
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum BenefitType
    {
        Cashback = 1,
        Points = 2,
        TravelInsurance = 3,
        VipLounge = 4
    }
}
