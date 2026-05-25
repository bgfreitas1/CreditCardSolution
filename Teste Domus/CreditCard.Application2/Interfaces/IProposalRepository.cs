using CreditCard.Domain2.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CreditCard.Application2.Interfaces
{
    public interface IProposalRepository
    {
        Task SaveAsync(Proposal proposal);

        Task<Proposal?> GetByIdAsync(Guid id);
    }
}
