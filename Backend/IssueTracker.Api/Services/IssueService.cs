using IssueTracker.Api.Data;
using IssueTracker.Api.DTOs;
using IssueTracker.Api.Exceptions;
using IssueTracker.Api.Interfaces;
using IssueTracker.Api.Models;

namespace IssueTracker.Api.Services;

public class IssueService : IIssueService
{
    private readonly IssueTrackerDbContext _context;

    public IssueService(IssueTrackerDbContext context)
    {
        _context = context;
    }

    public async Task<IssueResponseDto> CreateIssueAsync(CreateIssueDto dto)
    {
        ValidateTitleAndDescription(dto.Title, dto.Description);

        var issue = new Issue
        {
            Title = dto.Title,
            Description = dto.Description,
            Priority = dto.Priority,
            Status = Status.Open,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.Issues.Add(issue);
        await _context.SaveChangesAsync();

        return ToDto(issue);
    }

    public async Task<List<IssueResponseDto>> GetAllIssuesAsync(Status? status = null, Priority? priority = null, string? search = null)
    {
        IQueryable<Issue> query = _context.Issues;

        if (status is not null)
        {
            query = query.Where(i => i.Status == status);
        }

        if (priority is not null)
        {
            query = query.Where(i => i.Priority == priority);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(i => i.Title.ToLower().Contains(search.ToLower()));
        }

        // .NET 10 introduces System.Linq.AsyncEnumerable.ToListAsync, which collides
        // with EF Core's ToListAsync and makes extension-method syntax ambiguous.
        // Calling it as a static method sidesteps the overload resolution conflict.
        var issues = await Microsoft.EntityFrameworkCore.EntityFrameworkQueryableExtensions
            .ToListAsync(query);

        return issues.Select(ToDto).ToList();
    }

    public async Task<IssueResponseDto> GetIssueAsync(int id)
    {
        var issue = await FindIssueOrThrowAsync(id);
        return ToDto(issue);
    }

    public async Task<IssueResponseDto> UpdateIssueAsync(int id, UpdateIssueDto dto)
    {
        ValidateTitleAndDescription(dto.Title, dto.Description);

        var issue = await FindIssueOrThrowAsync(id);

        issue.Title = dto.Title;
        issue.Description = dto.Description;
        issue.Status = dto.Status;
        issue.Priority = dto.Priority;
        issue.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return ToDto(issue);
    }

    public async Task DeleteIssueAsync(int id)
    {
        var issue = await FindIssueOrThrowAsync(id);

        _context.Issues.Remove(issue);
        await _context.SaveChangesAsync();
    }

    private async Task<Issue> FindIssueOrThrowAsync(int id)
    {
        var issue = await _context.Issues.FindAsync(id);

        if (issue is null)
        {
            throw new NotFoundException($"Issue with id {id} was not found.");
        }

        return issue;
    }

    private static IssueResponseDto ToDto(Issue issue)
    {
        return new IssueResponseDto
        {
            Id = issue.Id,
            Title = issue.Title,
            Description = issue.Description,
            Status = issue.Status,
            Priority = issue.Priority,
            CreatedAt = issue.CreatedAt,
            UpdatedAt = issue.UpdatedAt
        };
    }

    private static void ValidateTitleAndDescription(string title, string? description)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ValidationException("Title is required.");
        }

        if (title.Length > 100)
        {
            throw new ValidationException("Title must not exceed 100 characters.");
        }

        if (description is not null && description.Length > 1000)
        {
            throw new ValidationException("Description must not exceed 1000 characters.");
        }
    }

}