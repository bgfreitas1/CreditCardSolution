using CreditCard.Application2.DTOs;
using CreditCard.Application2.Interfaces;
using CreditCard.Domain.Entities;
using CreditCard.Domain.Rules;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CreditCard.Application2.Services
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

        public async Task<ProposalResponse> CreateAsync(CreateProposalRequest request)
        {
            var proposal = new Proposal(request.CustomerName, request.CPF, request.Income, request.Investments, request.AccountYears, request.Offer);

            var eligible = EligibilityRule.ValidateOffer(request.Offer, request.Income, request.Investments, request.AccountYears);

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

            foreach (var benefit in request.Benefits)
            {
                var allowed = BenefitRule.IsBenefitAllowed(
                    request.Offer,
                    benefit,
                    request.Benefits);

                if (allowed)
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
