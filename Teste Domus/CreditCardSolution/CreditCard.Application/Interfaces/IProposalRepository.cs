using CreditCardSolution.API.CreditCard.Domain.Entities;

namespace CreditCardSolution.API.CreditCard.Application.Interfaces
{
    public interface IProposalRepository
    {
        Task SaveAsync(Proposal proposal);

        Task<Proposal?> GetByIdAsync(Guid id);
    }
}
