using LedgerLens.IdentityAccessDemo.Api.Features.Users.Create;
using LedgerLens.IdentityAccessDemo.Api.Features.Users.GetOne;

namespace LedgerLens.IdentityAccessDemo.Api;

public static class IdentityAccessDemoEndpoints
{
    public static IEndpointRouteBuilder MapIdentityAccessDemoEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var users = endpoints.MapGroup("/v1");
        users.MapUsersCreate();
        users.MapUsersGetOne();
        users.MapPost("/error-messages/get-one", async (
            ErrorMessageResolveRequest request, HttpContext context,
            IIdentityDemoErrorMessageResolver messages, IdentityDemoProblemFactory problems) =>
        {
            if (string.IsNullOrWhiteSpace(request.Code) || !request.Code.StartsWith("identity_demo.", StringComparison.Ordinal) ||
                request.Code.Length > 160 || request.Values is { Length: > 8 } ||
                request.Values?.Any(value => value is null || value.Length > 320) == true)
                return await problems.CreateAsync(context, StatusCodes.Status400BadRequest, IdentityDemoErrorCodes.InvalidRequest, "request");
            var resolved = await messages.ResolveAsync(request.Code, request.Values ?? [], context.RequestAborted);
            return LedgerLens.ServiceDefaults.ApiResults.Ok(context, resolved);
        }).WithName("ErrorMessagesGetOne");
        return endpoints;
    }
}
