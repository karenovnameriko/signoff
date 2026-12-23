using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using Signoff.Approvals.Api.Data;
using Signoff.Approvals.Domain;

namespace Signoff.Approvals.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class ApprovalRoutesController : ControllerBase
{
    private readonly ApprovalsDbContext _db;

    public ApprovalRoutesController(ApprovalsDbContext db)
    {
        _db = db;
    }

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
    public async Task<IActionResult> CreateRoute(
        [FromBody] CreateRouteRequest request)
    {
        var snapshot = new StoredApprovalRoute
        {
            Stages = request.Stages.Select(stage => new StoredApprovalStage
            {
                Name = stage.Name,
                ApproverIds = stage.ApproverIds
            }).ToList()
        };

        var route = RestoreRoute(snapshot);
        var id = Guid.NewGuid();

        _db.Routes.Add(new ApprovalRouteRecord
        {
            Id = id,
            Data = JsonSerializer.Serialize(snapshot)
        });

        await _db.SaveChangesAsync();

        return Ok(new
        {
            id,
            status = route.Status.ToString()
        });
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetRoute(Guid id)
    {
        var record = await _db.Routes.FindAsync(id);

        if (record == null)
            return NotFound();

        var snapshot =
            JsonSerializer.Deserialize<StoredApprovalRoute>(record.Data);

        if (snapshot == null)
            return StatusCode(500);

        var route = RestoreRoute(snapshot);

        return Ok(new
        {
            id,
            status = route.Status.ToString()
        });
    }

    [HttpPost("{id:guid}/decisions")]
    public async Task<IActionResult> MakeDecision(
        Guid id,
        [FromBody] MakeDecisionRequest request)
    {
        var record = await _db.Routes.FindAsync(id);

        if (record == null)
            return NotFound();

        if (!Enum.TryParse<DecisionType>(
                request.Decision, true, out var decision))
            return BadRequest("Неизвестное решение.");

        var snapshot =
            JsonSerializer.Deserialize<StoredApprovalRoute>(record.Data);

        if (snapshot == null)
            return StatusCode(500);

        var route = RestoreRoute(snapshot);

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

        snapshot.Decisions.Add(new StoredDecision
        {
            ApproverId = request.ApproverId,
            Decision = decision.ToString()
        });

        record.Data = JsonSerializer.Serialize(snapshot);
        await _db.SaveChangesAsync();

        return Ok(new
        {
            id,
            status = route.Status.ToString()
        });
    }

    private static ApprovalRoute RestoreRoute(StoredApprovalRoute snapshot)
    {
        var route = new ApprovalRoute(
            snapshot.Stages.Select(stage =>
                new ApprovalStage(stage.Name, stage.ApproverIds)));

        foreach (var saved in snapshot.Decisions)
        {
            if (!Enum.TryParse<DecisionType>(
                    saved.Decision, true, out var decision))
                throw new InvalidOperationException(
                    "Неизвестное сохранённое решение.");

            route.Decide(saved.ApproverId, decision);
        }

        return route;
    }
}

public record CreateRouteRequest(List<ApprovalStageRequest> Stages);

public record ApprovalStageRequest(string Name, List<Guid> ApproverIds);

public record MakeDecisionRequest(Guid ApproverId, string Decision);

public class StoredApprovalRoute
{
    public List<StoredApprovalStage> Stages { get; set; } = new();
    public List<StoredDecision> Decisions { get; set; } = new();
}

public class StoredApprovalStage
{
    public string Name { get; set; } = "";
    public List<Guid> ApproverIds { get; set; } = new();
}

public class StoredDecision
{
    public Guid ApproverId { get; set; }
    public string Decision { get; set; } = "";
}
