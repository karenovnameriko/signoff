using Microsoft.AspNetCore.Mvc;
using Signoff.Approvals.Domain;

namespace Signoff.Approvals.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ApprovalRoutesController : ControllerBase
{
    private static readonly Dictionary<Guid, ApprovalRoute> Routes = new();

    [HttpGet("status")]
    public IActionResult GetStatus()
    {
        return Ok(new
        {
            service = "Approvals",
            status = "Running"
        });
    }

    [HttpPost]
    public IActionResult CreateRoute([FromBody] CreateRouteRequest request)
    {
        var stages = request.Stages
            .Select(stage => new ApprovalStage(stage.Name, stage.ApproverIds))
            .ToList();

        var route = new ApprovalRoute(stages);
        var id = Guid.NewGuid();

        Routes[id] = route;

        return Ok(new
        {
            id,
            status = route.Status.ToString()
        });
    }

    [HttpGet("{id:guid}")]
    public IActionResult GetRoute(Guid id)
    {
        if (!Routes.TryGetValue(id, out var route))
            return NotFound();

        return Ok(new
        {
            id,
            status = route.Status.ToString()
        });
    }
    
    [HttpPost("{id:guid}/decisions")]
    public IActionResult MakeDecision(Guid id, [FromBody] MakeDecisionRequest request)
    {
        if (!Routes.TryGetValue(id, out var route))
            return NotFound();

        if (!Enum.TryParse<DecisionType>(request.Decision, true, out var decision))
            return BadRequest("Неизвестное решение.");

        try
        {
            route.Decide(request.ApproverId, decision);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }

        return Ok(new
        {
            id,
            status = route.Status.ToString()
        });
    }
}

public record CreateRouteRequest(List<ApprovalStageRequest> Stages);

public record ApprovalStageRequest(string Name, List<Guid> ApproverIds);
public record MakeDecisionRequest(Guid ApproverId, string Decision);