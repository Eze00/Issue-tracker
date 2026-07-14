using System.Text.Json;
using FluentAssertions;
using IssueTracker.Api.Exceptions;
using IssueTracker.Api.Middleware;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;

namespace IssueTracker.Api.Tests.Middleware;

public class ExceptionHandlingMiddlewareTests
{
    private static async Task<(int StatusCode, string Body)> InvokeWithExceptionAsync(Exception exception)
    {
        var context = new DefaultHttpContext();
        context.Response.Body = new MemoryStream();

        var middleware = new ExceptionHandlingMiddleware(
            _ => throw exception,
            NullLogger<ExceptionHandlingMiddleware>.Instance);

        await middleware.InvokeAsync(context);

        context.Response.Body.Seek(0, SeekOrigin.Begin);
        var body = await new StreamReader(context.Response.Body).ReadToEndAsync();

        return (context.Response.StatusCode, body);
    }

    [Fact]
    public async Task InvokeAsync_ShouldReturn400_WhenValidationExceptionThrown()
    {
        var (statusCode, body) = await InvokeWithExceptionAsync(new ValidationException("Title is required."));

        statusCode.Should().Be(400);
        body.Should().Contain("Title is required.");
    }

    [Fact]
    public async Task InvokeAsync_ShouldReturn404_WhenNotFoundExceptionThrown()
    {
        var (statusCode, body) = await InvokeWithExceptionAsync(new NotFoundException("Issue with id 1 was not found."));

        statusCode.Should().Be(404);
        body.Should().Contain("Issue with id 1 was not found.");
    }

    [Fact]
    public async Task InvokeAsync_ShouldReturn500_AndHideMessage_WhenUnexpectedExceptionThrown()
    {
        var (statusCode, body) = await InvokeWithExceptionAsync(new InvalidOperationException("db connection string leaked"));

        statusCode.Should().Be(500);
        body.Should().NotContain("db connection string leaked");
        body.Should().Contain("An unexpected error occurred.");
    }
}