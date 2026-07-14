using IssueTracker.Api.Services;
using IssueTracker.Api.Models;
using IssueTracker.Api.Data;
using IssueTracker.Api.DTOs;
using IssueTracker.Api.Exceptions;
using Microsoft.EntityFrameworkCore;
using FluentAssertions;

namespace IssueTracker.Api.Tests.Services
{
    public class IssueServiceTests
    {
        private static IssueTrackerDbContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<IssueTrackerDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new IssueTrackerDbContext(options);
        }

        [Fact]
        public async Task CreateIssue_ShouldCreateIssue()
        {
            var context = CreateContext();
            var service = new IssueService(context);

            var dto = new CreateIssueDto
            {
                Title = "Login button broken",
                Description = "Clicking the login button does nothing",
                Priority = Priority.High
            };

            var result = await service.CreateIssueAsync(dto);

            result.Id.Should().BeGreaterThan(0);
            result.Title.Should().Be(dto.Title);
            result.Description.Should().Be(dto.Description);
            result.Priority.Should().Be(Priority.High);
            result.Status.Should().Be(Status.Open);
        }

        [Fact]
        public async Task CreateIssue_ShouldThrow_WhenTitleMissing()
        {
            using var context = CreateContext();
            var service = new IssueService(context);

            var dto = new CreateIssueDto
            {
                Title = string.Empty,
                Priority = Priority.Medium
            };

            var act = () => service.CreateIssueAsync(dto);

            await act.Should().ThrowAsync<ValidationException>();
        }

        [Fact]
        public async Task CreateIssue_ShouldThrow_WhenTitleExceedsMaxLength()
        {
            using var context = CreateContext();
            var service = new IssueService(context);

            var dto = new CreateIssueDto
            {
                Title = new string('a', 101),
                Priority = Priority.Medium
            };

            var act = () => service.CreateIssueAsync(dto);

            await act.Should().ThrowAsync<ValidationException>();
        }

        [Fact]
        public async Task CreateIssue_ShouldThrow_WhenDescriptionExceedsMaxLength()
        {
            using var context = CreateContext();
            var service = new IssueService(context);

            var dto = new CreateIssueDto
            {
                Title = "Valid title",
                Description = new string('a', 1001),
                Priority = Priority.Medium
            };

            var act = () => service.CreateIssueAsync(dto);

            await act.Should().ThrowAsync<ValidationException>();
        }

        [Fact]
        public async Task GetAllIssues_ShouldReturnAllIssues()
        {
            using var context = CreateContext();
            var service = new IssueService(context);

            await service.CreateIssueAsync(new CreateIssueDto { Title = "BUtton height should be 16px instead of 20px", Priority = Priority.Low });
            await service.CreateIssueAsync(new CreateIssueDto { Title = "Db call takes 5 seconds", Priority = Priority.High });

            var result = await service.GetAllIssuesAsync();

            result.Should().HaveCount(2);
        }

        [Fact]
        public async Task GetAllIssues_ShouldReturnEmptyList_WhenNoIssuesExist()
        {
            using var context = CreateContext();
            var service = new IssueService(context);

            var result = await service.GetAllIssuesAsync();

            result.Should().BeEmpty();
        }

        [Fact]
        public async Task GetAllIssues_ShouldFilterByStatus()
        {
            using var context = CreateContext();
            var service = new IssueService(context);

            var issue1 = await service.CreateIssueAsync(new CreateIssueDto { Title = "Issue 1", Priority = Priority.Low });
            await service.CreateIssueAsync(new CreateIssueDto { Title = "Issue 2", Priority = Priority.Low });
            await service.UpdateIssueAsync(issue1.Id, new UpdateIssueDto
            {
                Title = issue1.Title,
                Priority = issue1.Priority,
                Status = Status.InProgress
            });

            var result = await service.GetAllIssuesAsync(status: Status.InProgress);

            result.Should().HaveCount(1);
            result[0].Id.Should().Be(issue1.Id);
        }

        [Fact]
        public async Task GetAllIssues_ShouldFilterByPriority()
        {
            using var context = CreateContext();
            var service = new IssueService(context);

            await service.CreateIssueAsync(new CreateIssueDto { Title = "Issue 1", Priority = Priority.Critical });
            await service.CreateIssueAsync(new CreateIssueDto { Title = "Issue 2", Priority = Priority.Low });

            var result = await service.GetAllIssuesAsync(priority: Priority.Critical);

            result.Should().HaveCount(1);
            result[0].Priority.Should().Be(Priority.Critical);
        }

        [Fact]
        public async Task GetAllIssues_ShouldFilterBySearch()
        {
            using var context = CreateContext();
            var service = new IssueService(context);

            await service.CreateIssueAsync(new CreateIssueDto { Title = "Login button broken", Priority = Priority.Low });
            await service.CreateIssueAsync(new CreateIssueDto { Title = "Signup page crash", Priority = Priority.Low });

            var result = await service.GetAllIssuesAsync(search: "login");

            result.Should().HaveCount(1);
            result[0].Title.Should().Be("Login button broken");
        }

        [Fact]
        public async Task GetIssue_ShouldReturnIssue()
        {
            using var context = CreateContext();
            var service = new IssueService(context);

            var created = await service.CreateIssueAsync(new CreateIssueDto
            {
                Title = "Login button broken",
                Priority = Priority.High
            });

            var result = await service.GetIssueAsync(created.Id);

            result.Id.Should().Be(created.Id);
            result.Title.Should().Be(created.Title);
        }

        [Fact]
        public async Task GetIssue_ShouldThrow_WhenIssueMissing()
        {
            using var context = CreateContext();
            var service = new IssueService(context);

            var act = () => service.GetIssueAsync(999);

            await act.Should().ThrowAsync<NotFoundException>();
        }

        [Fact]
        public async Task UpdateIssue_ShouldUpdateIssue()
        {
            using var context = CreateContext();
            var service = new IssueService(context);

            var created = await service.CreateIssueAsync(new CreateIssueDto
            {
                Title = "Login button broken",
                Priority = Priority.High
            });

            var dto = new UpdateIssueDto
            {
                Title = "Login button fixed",
                Description = "Root cause was a null check",
                Priority = Priority.Low,
                Status = Status.Resolved
            };

            var result = await service.UpdateIssueAsync(created.Id, dto);

            result.Title.Should().Be(dto.Title);
            result.Description.Should().Be(dto.Description);
            result.Priority.Should().Be(dto.Priority);
            result.Status.Should().Be(dto.Status);
            result.UpdatedAt.Should().BeAfter(created.UpdatedAt);
        }

        [Fact]
        public async Task UpdateIssue_ShouldThrow_WhenTitleExceedsMaxLength()
        {
            using var context = CreateContext();
            var service = new IssueService(context);

            var created = await service.CreateIssueAsync(new CreateIssueDto
            {
                Title = "Valid title",
                Priority = Priority.Medium
            });

            var dto = new UpdateIssueDto
            {
                Title = new string('a', 101),
                Priority = Priority.Medium,
                Status = Status.Open
            };

            var act = () => service.UpdateIssueAsync(created.Id, dto);

            await act.Should().ThrowAsync<ValidationException>();
        }

        [Fact]
        public async Task UpdateIssue_ShouldThrow_WhenIssueMissing()
        {
            using var context = CreateContext();
            var service = new IssueService(context);

            var dto = new UpdateIssueDto
            {
                Title = "Doesn't matter",
                Priority = Priority.Low,
                Status = Status.Open
            };

            var act = () => service.UpdateIssueAsync(999, dto);

            await act.Should().ThrowAsync<NotFoundException>();
        }

        [Fact]
        public async Task DeleteIssue_ShouldDeleteIssue()
        {
            using var context = CreateContext();
            var service = new IssueService(context);

            var created = await service.CreateIssueAsync(new CreateIssueDto
            {
                Title = "Login button broken",
                Priority = Priority.High
            });

            await service.DeleteIssueAsync(created.Id);

            var act = () => service.GetIssueAsync(created.Id);
            await act.Should().ThrowAsync<NotFoundException>();
        }

        [Fact]
        public async Task DeleteIssue_ShouldThrow_WhenIssueMissing()
        {
            using var context = CreateContext();
            var service = new IssueService(context);

            var act = () => service.DeleteIssueAsync(999);

            await act.Should().ThrowAsync<NotFoundException>();
        }
    }
}
