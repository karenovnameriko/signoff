using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net.Http.Json;
using Signoff.Documents.Api.Data;

namespace Signoff.Documents.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class DocumentsController : ControllerBase
{
    private readonly DocumentsDbContext _db;
    private readonly IHttpClientFactory _httpClientFactory;

    public DocumentsController(
        DocumentsDbContext db,
        IHttpClientFactory httpClientFactory)
    {
        _db = db;
        _httpClientFactory = httpClientFactory;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var documents = await _db.Documents.ToListAsync();

        var client = _httpClientFactory.CreateClient();
        client.BaseAddress = new Uri(
            HttpContext.RequestServices.GetRequiredService<IConfiguration>()
                .GetValue<string>("ApprovalsApi:BaseUrl")
            ?? "http://localhost:5132/");

        if (Request.Headers.TryGetValue("Authorization", out var authorization))
            client.DefaultRequestHeaders.TryAddWithoutValidation(
                "Authorization", authorization.ToString());

        foreach (var document in documents)
        {
            if (!document.ApprovalRouteId.HasValue)
                continue;

            var response = await client.GetAsync(
                $"api/ApprovalRoutes/{document.ApprovalRouteId}");

            if (!response.IsSuccessStatusCode)
                continue;

            var route = await response.Content
                .ReadFromJsonAsync<CreateApprovalRouteResponse>();

            if (route != null)
                document.Status = route.Status;
        }

        await _db.SaveChangesAsync();

        return Ok(documents);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var document = await _db.Documents.FindAsync(id);

        if (document == null)
            return NotFound();

        if (document.ApprovalRouteId.HasValue)
        {
            var client = _httpClientFactory.CreateClient();
            client.BaseAddress = new Uri(
            HttpContext.RequestServices.GetRequiredService<IConfiguration>()
                    .GetValue<string>("ApprovalsApi:BaseUrl")
                ?? "http://localhost:5132/");
            if (Request.Headers.TryGetValue("Authorization", out var authorization))
                client.DefaultRequestHeaders.TryAddWithoutValidation("Authorization", authorization.ToString());

            var response = await client.GetAsync(
                $"api/ApprovalRoutes/{document.ApprovalRouteId}");

            if (response.IsSuccessStatusCode)
            {
                var route = await response.Content
                    .ReadFromJsonAsync<CreateApprovalRouteResponse>();

                if (route != null)
                {
                    document.Status = route.Status;
                    await _db.SaveChangesAsync();
                }
            }
        }

        return Ok(document);
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateDocumentRequest request)
    {
        var document = new Document
        {
            Id = Guid.NewGuid(),
            Title = request.Title,
            Content = request.Content,
            Status = "Draft",
            CreatedAt = DateTime.UtcNow
        };

        _db.Documents.Add(document);
        await _db.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetById),
            new { id = document.Id },
            document);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdateDocumentRequest request)
    {
        var document = await _db.Documents.FindAsync(id);

        if (document == null)
            return NotFound();

        if (document.Status != "Draft")
            return BadRequest("Можно изменять только черновики.");

        document.Title = request.Title;
        document.Content = request.Content;

        await _db.SaveChangesAsync();

        return Ok(document);
    }

    [HttpPost("{id:guid}/submit")]
    public async Task<IActionResult> SubmitForApproval(
        Guid id,
        [FromBody] SubmitDocumentRequest request)
    {
        var document = await _db.Documents.FindAsync(id);

        if (document == null)
            return NotFound();

        if (document.Status != "Draft")
            return BadRequest("На согласование можно отправить только черновик.");

        var client = _httpClientFactory.CreateClient();
        client.BaseAddress = new Uri(
            HttpContext.RequestServices.GetRequiredService<IConfiguration>()
                    .GetValue<string>("ApprovalsApi:BaseUrl")
                ?? "http://localhost:5132/");
            if (Request.Headers.TryGetValue("Authorization", out var authorization))
                client.DefaultRequestHeaders.TryAddWithoutValidation("Authorization", authorization.ToString());

        var response = await client.PostAsJsonAsync(
            "api/ApprovalRoutes",
            new { stages = request.Stages });

        if (!response.IsSuccessStatusCode)
            return StatusCode(502, "Не удалось создать маршрут согласования.");

        var route = await response.Content
            .ReadFromJsonAsync<CreateApprovalRouteResponse>();

        if (route == null)
            return StatusCode(502, "Approvals API вернул пустой ответ.");

        document.Status = "Pending";
        document.ApprovalRouteId = route.Id;

        await _db.SaveChangesAsync();

        return Ok(new
        {
            document.Id,
            document.Status,
            document.ApprovalRouteId
        });
    }
}

public class Document
{
    public Guid Id { get; set; }
    public string Title { get; set; } = "";
    public string Content { get; set; } = "";
    public string Status { get; set; } = "";
    public DateTime CreatedAt { get; set; }
    public Guid? ApprovalRouteId { get; set; }
}

public record CreateDocumentRequest(string Title, string Content);

public record UpdateDocumentRequest(string Title, string Content);

public record SubmitDocumentRequest(List<ApprovalStageRequest> Stages);

public record ApprovalStageRequest(string Name, List<Guid> ApproverIds);

public record CreateApprovalRouteResponse(Guid Id, string Status);