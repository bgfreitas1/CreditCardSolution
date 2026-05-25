using CreditCardSolution.API.CreditCard.Application.DTOs;
using CreditCardSolution.API.CreditCard.Application.Interfaces;
using CreditCardSolution.API.CreditCard.Domain.Entities;
using CreditCardSolution.API.CreditCard.Domain.Enums;
using CreditCardSolution.API.CreditCard.Domain.Rules;

namespace CreditCardSolution.API.CreditCard.Application.Services
{
    public class ProposalService
    {
        private readonly ILogger<ProposalService> _logger;
        private readonly IProposalRepository _repository;

        public ProposalService(IProposalRepository repository, ILogger<ProposalService> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task<ProposalResponse> CreateCreditCardProposal(CreateProposalRequest request)
        {
            var proposal = new Proposal(request.CustomerName, request.CPF, request.Income, request.Investments, request.AccountYears, request.Offer);

            var eligible = EligibilityRule.ValidateOffer(request.Offer, request.Income, request.Investments, request.AccountYears);

            var benefitsRequested = request.Benefits;

            if (!eligible)
            {
                proposal.Reject();

                await _repository.SaveAsync(proposal);

                return new ProposalResponse
                {
                    Approved = false,
                    Status = "REJECTED",
                    CardCreated = false,
                    BenefitsActivated = new()
                };
            }           

            proposal.Approve();
           
            foreach (var benefit in benefitsRequested)
            {
                var eligibleBenefit = BenefitEligibilityRule.IsEligible(request.Offer, benefit);

                if (eligibleBenefit)
                {
                    proposal.AddBenefit(new Benefit(benefit));
                }
            }

            await _repository.SaveAsync(proposal);

            return new ProposalResponse
            {
                Approved = true,
                Status = "APPROVED",
                CardCreated = true,
                BenefitsActivated = [.. proposal.Benefits.Select(x => x.Type.ToString())]
            };
        }           
    }
}
