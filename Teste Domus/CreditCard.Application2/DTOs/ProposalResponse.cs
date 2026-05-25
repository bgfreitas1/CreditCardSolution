using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CreditCard.Application2.DTOs
{
    public class ProposalResponse
    {
        public bool Approved { get; set; }

        public string Status { get; set; }

        public bool CardCreated { get; set; }

        public List<string> BenefitsActivated { get; set; }
    }
}
