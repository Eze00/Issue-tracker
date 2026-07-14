using IssueTracker.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace IssueTracker.Api.Data;

public class IssueTrackerDbContext : DbContext
{
    public IssueTrackerDbContext(DbContextOptions<IssueTrackerDbContext> options)
        : base(options)
    {
    }

    public DbSet<Issue> Issues => Set<Issue>();
}