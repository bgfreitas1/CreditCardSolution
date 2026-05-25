using System.Text.Json.Serialization;

namespace CreditCardSolution.API.CreditCard.Domain.Enums
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum ProposalStatus
    {
        Pending = 1,
        Approved = 2,
        Rejected = 3
    }
}
