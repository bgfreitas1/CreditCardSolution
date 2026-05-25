using CreditCard.Application.Interfaces;
using CreditCard.Domain.Entities;
using CreditCard.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CreditCard.Infrastructure.Repositories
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

        public async Task<Proposal?> GetByIdAsync(Guid id)
        {
            return await _context.Proposals.Include(x => x.Benefits).FirstOrDefaultAsync(x => x.Id == id);
        }
    }
}
