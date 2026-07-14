using IssueTracker.Api.DTOs;
using IssueTracker.Api.Models;

namespace IssueTracker.Api.Interfaces;

public interface IIssueService
{
    /// <summary>
    /// Creates a new issue with the given details.
    /// </summary>
    Task<IssueResponseDto> CreateIssueAsync(CreateIssueDto dto);

    /// <summary>
    /// Retrieves all issues, optionally filtered by status, priority, and a case-insensitive title search.
    /// </summary>
    Task<List<IssueResponseDto>> GetAllIssuesAsync(Status? status = null, Priority? priority = null, string? search = null);

    /// <summary>
    /// Retrieves a single issue by id.
    /// Throws NotFoundException if no issue exists with the given id.
    /// </summary>
    Task<IssueResponseDto> GetIssueAsync(int id);

    /// <summary>
    /// Updates an existing issue.
    /// Throws NotFoundException if no issue exists with the given id.
    /// </summary>
    Task<IssueResponseDto> UpdateIssueAsync(int id, UpdateIssueDto dto);

    /// <summary>
    /// Deletes an existing issue.
    /// Throws NotFoundException if no issue exists with the given id.
    /// </summary>
    Task DeleteIssueAsync(int id);
}