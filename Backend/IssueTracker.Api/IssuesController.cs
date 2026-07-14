using IssueTracker.Api.DTOs;
using IssueTracker.Api.Interfaces;
using IssueTracker.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace IssueTracker.Api.Controllers;

[ApiController]
[Route("api/issues")]
public class IssuesController : ControllerBase
{
    private readonly IIssueService _issueService;

    public IssuesController(IIssueService issueService)
    {
        _issueService = issueService;
    }

    [HttpGet]
    public async Task<ActionResult<List<IssueResponseDto>>> GetAll([FromQuery] Status? status, [FromQuery] Priority? priority, [FromQuery] string? search)
    {
        var issues = await _issueService.GetAllIssuesAsync(status, priority, search);
        return Ok(issues);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<IssueResponseDto>> Get(int id)
    {
        var issue = await _issueService.GetIssueAsync(id);
        return Ok(issue);
    }

    [HttpPost]
    public async Task<ActionResult<IssueResponseDto>> Create(CreateIssueDto dto)
    {
        var issue = await _issueService.CreateIssueAsync(dto);
        return CreatedAtAction(nameof(Get), new { id = issue.Id }, issue);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<IssueResponseDto>> Update(int id, UpdateIssueDto dto)
    {
        var issue = await _issueService.UpdateIssueAsync(id, dto);
        return Ok(issue);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _issueService.DeleteIssueAsync(id);
        return NoContent();
    }
}