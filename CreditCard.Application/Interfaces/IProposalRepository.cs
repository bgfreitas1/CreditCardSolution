using CreditCard.Domain.Entities;

namespace CreditCard.Application.Interfaces
{
    public interface IProposalRepository
    {
        Task SaveAsync(Proposal proposal);

        Task<Proposal?> GetByIdAsync(Guid id);
    }
}
