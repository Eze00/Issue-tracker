using IssueTracker.Api.Models;
namespace IssueTracker.Api.DTOs
{
    public class CreateIssueDto
    {
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }

        public Priority Priority { get; set; }


    }
}
