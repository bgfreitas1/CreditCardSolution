using CreditCardSolution.API.CreditCard.Domain.Enums;

namespace CreditCardSolution.API.CreditCard.Domain.Entities
{
    public class Benefit
    {
        public Guid Id { get; private set; }

        public BenefitType Type { get; private set; }

        public bool Active { get; private set; }

        private Benefit()
        {
        }

        public Benefit(BenefitType type)
        {
            Id = Guid.NewGuid();
            Type = type;
            Active = true;
        }
    }
}
