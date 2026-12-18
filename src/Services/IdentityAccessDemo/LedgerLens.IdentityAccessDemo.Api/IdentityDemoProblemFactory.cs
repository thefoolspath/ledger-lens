using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace LedgerLens.IdentityAccessDemo.Api;

public sealed class IdentityDemoProblemFactory(IIdentityDemoErrorMessageResolver messages)
{
    public async Task<IResult> CreateAsync(HttpContext context, int status, string code,
        string? validationField = null, IReadOnlyList<string>? values = null)
    {
        var resolved = await messages.ResolveAsync(code, values ?? [], context.RequestAborted);
        ProblemDetails problem = validationField is null
            ? new ProblemDetails()
            : new ValidationProblemDetails(new Dictionary<string, string[]>
            {
                [validationField] = [resolved.Detail],
            });
        problem.Type = "about:blank";
        problem.Title = resolved.Title;
        problem.Status = status;
        problem.Detail = resolved.Detail;
        problem.Instance = context.Request.Path;
        problem.Extensions["code"] = code;
        problem.Extensions["traceId"] = Activity.Current?.TraceId.ToString() ?? context.TraceIdentifier;
        problem.Extensions["correlationId"] = context.TraceIdentifier;
        if (values is { Count: > 0 })
            problem.Extensions["messageArgs"] = values;
        return Results.Json(problem, statusCode: status, contentType: "application/problem+json");
    }
}
