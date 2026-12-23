using Microsoft.EntityFrameworkCore;
using Signoff.Documents.Api.Controllers;

namespace Signoff.Documents.Api.Data;

public class DocumentsDbContext : DbContext
{
    public DocumentsDbContext(DbContextOptions<DocumentsDbContext> options)
        : base(options)
    {
    }

    public DbSet<Document> Documents => Set<Document>();
}