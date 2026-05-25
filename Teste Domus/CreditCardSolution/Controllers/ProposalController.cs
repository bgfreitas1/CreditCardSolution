using CreditCard.Application.DTOs;
using CreditCard.Application.Services;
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
        _logger.LogInformation("Creating new Proposal: {proposalId}", request.CPF);
        var maskedCpf = $"{request.CPF[..3]}******{request.CPF[^2..]}";
        var result = await _service.CreateAsync(request);

        if (result == null)
        {
            _logger.LogError("Failed to create new Proposal with cpf {cpf}", maskedCpf);
            return NotFound();
        }

        return Ok(result);
    }
}