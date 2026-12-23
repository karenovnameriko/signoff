using Microsoft.EntityFrameworkCore;

namespace Signoff.Approvals.Api.Data;

public class ApprovalRouteRecord
{
    public Guid Id { get; set; }
    public string Data { get; set; } = "";
}

public class ApprovalsDbContext : DbContext
{
    public ApprovalsDbContext(DbContextOptions<ApprovalsDbContext> options)
        : base(options)
    {
    }

    public DbSet<ApprovalRouteRecord> Routes => Set<ApprovalRouteRecord>();
}