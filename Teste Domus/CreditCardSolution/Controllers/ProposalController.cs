using CreditCardSolution.API.CreditCard.Application.DTOs;
using CreditCardSolution.API.CreditCard.Application.Services;
using CreditCardSolution.API.CreditCard.Domain.Rules;
using Microsoft.AspNetCore.Mvc;

namespace CreditCard.API.Controllers;

[ApiController]
[Route("api/proposals/v1")]
public class ProposalController : ControllerBase
{
    private readonly ILogger<ProposalService> _logger;
    private readonly ProposalService _service;

    public ProposalController(ProposalService service, ILogger<ProposalService> logger)
    {
        _service = service;
        _logger = logger;
    }

    [HttpPost]
    [ProducesResponseType(200, Type = typeof(List<CreateProposalRequest>))]
    [ProducesResponseType(400)]
    [ProducesResponseType(401)]
    public async Task<IActionResult> Create([FromBody] CreateProposalRequest request)
    {
        if (BenefitEligibilityRule.HasConflict(request.Benefits))
        {
            var message = "Invalid benefit combination: Cashback and Points cannot be used together.";

            _logger.LogInformation(message);
            return BadRequest(message);
        }

        if (!ValidationCpf.Validar(request.CPF))
        {
            _logger.LogInformation("CPF invalid: {proposalId}", request.CPF);
            return BadRequest("CPF invalid.");
        }

        _logger.LogInformation("Creating new Proposal: {proposalId}", request.CPF);
        
        var result = await _service.CreateCreditCardProposal(request);

        if (result == null)
        {
            _logger.LogError("Failed to create new Proposal with name {name}", request.CustomerName);
            return NotFound();
        }

        return Ok(result);
    }
}