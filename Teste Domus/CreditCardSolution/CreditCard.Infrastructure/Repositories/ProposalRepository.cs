using CreditCardSolution.API.CreditCard.Application.Interfaces;
using CreditCardSolution.API.CreditCard.Domain.Entities;
using CreditCardSolution.API.CreditCard.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CreditCardSolution.API.CreditCard.Infrastructure.Repositories
{
    public class ProposalRepository : IProposalRepository
    {
        private readonly AppDbContext _context;

        public ProposalRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task SaveAsync(Proposal proposal)
        {
            _context.Proposals.Add(proposal);
            await _context.SaveChangesAsync();
        }

        public async Task<Proposal> GetByIdAsync(Guid id)
        {
            return await _context.Proposals.Include(x => x.Benefits).FirstOrDefaultAsync(x => x.Id == id);
        }
    }
}
