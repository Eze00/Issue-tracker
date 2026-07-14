using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace IssueTracker.Api.Data;

// Used only by 'dotnet ef' commands at design time to construct the DbContext
// without needing to spin up the full application host.
public class IssueTrackerDbContextFactory : IDesignTimeDbContextFactory<IssueTrackerDbContext>
{
    public IssueTrackerDbContext CreateDbContext(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json")
            .Build();

        var optionsBuilder = new DbContextOptionsBuilder<IssueTrackerDbContext>();
        optionsBuilder.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));

        return new IssueTrackerDbContext(optionsBuilder.Options);
    }
}