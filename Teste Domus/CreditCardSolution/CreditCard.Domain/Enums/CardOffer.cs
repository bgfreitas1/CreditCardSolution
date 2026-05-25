using System.Text.Json.Serialization;

namespace CreditCardSolution.API.CreditCard.Domain.Enums
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum CardOffer
    {
        OfferA = 1,
        OfferB = 2,
        OfferC = 3
    }
}
