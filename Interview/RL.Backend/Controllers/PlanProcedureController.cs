using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using RL.Backend.Commands;
using RL.Backend.Models;
using RL.Data;
using RL.Data.DataModels;

namespace RL.Backend.Controllers;

[ApiController]
[Route("[controller]")]
public class PlanProcedureController : ControllerBase
{
    private readonly ILogger<PlanProcedureController> _logger;
    private readonly RLContext _context;
    private readonly IMediator _mediator;

    public PlanProcedureController(ILogger<PlanProcedureController> logger, RLContext context, IMediator mediator)
    {
        _logger = logger;
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
    }

    [HttpGet]
    [EnableQuery]
    public IEnumerable<PlanProcedure> Get()
    {
        return _context.PlanProcedures;
    }

    [HttpGet("plan-details")]
    public IActionResult getPlanDetails([FromQuery] int planId, [FromQuery] int procedureId)
    {
        // Check if planId and procedureId are valid (e.g., greater than 0)
        if (planId <= 0)
            return BadRequest("Invalid planId.");

        if (procedureId <= 0)
            return BadRequest("Invalid procedureId.");

        // Optionally check if the planId and procedureId exist in the database
        var planExists = _context.Plans.Any(p => p.PlanId == planId);
        if (!planExists)
            return NotFound("Plan not found.");

        var procedureExists = _context.Procedures.Any(p => p.ProcedureId == procedureId);
        if (!procedureExists)
            return NotFound("Procedure not found.");

        var planDetails = _context.PlanProcedureUsers
            .Where(x => x.PlanId == planId && x.ProcedureId == procedureId)
            .Select(x => new {
                x.Id,
                x.PlanId,
                x.ProcedureId,
                x.UserId,
                User = new
                {
                    x.User.UserId,
                    x.User.Name
                }
            })
            .ToList();

        if (planDetails == null || !planDetails.Any())
            return NotFound("No plan details found.");

        return Ok(planDetails);
    }

    [HttpPost("assign-users")]
    public async Task<IActionResult> AssignUsersToPlanProcedure([FromBody] AssignUsersToPlanProcedureCommand command, CancellationToken token)
    {
        var response = await _mediator.Send(command, token);

        return response.ToActionResult();
    }
}
