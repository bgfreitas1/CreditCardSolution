using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CreditCard.Domain2.Entities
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
