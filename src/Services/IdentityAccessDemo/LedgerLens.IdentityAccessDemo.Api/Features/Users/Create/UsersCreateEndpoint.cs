using LedgerLens.Application.Abstractions;
using LedgerLens.IdentityAccessDemo.Application.Features.Users.Create;

namespace LedgerLens.IdentityAccessDemo.Api.Features.Users.Create;

public static class UsersCreateEndpoint
{
    public static RouteHandlerBuilder MapUsersCreate(this IEndpointRouteBuilder endpoints) =>
        endpoints.MapPost("/users/create", async (
            UsersCreateCommand command,
            HttpContext context,
            IdentityDemoProblemFactory problems,
            ICommandHandler<UsersCreateCommand, UsersCreateResult> handler,
            CancellationToken cancellationToken) =>
        {
            var result = await handler.HandleAsync(command, cancellationToken);
            return await UsersCreateHttpResultMapper.MapAsync(result, context, problems);
        }).WithName("UsersCreate");
}
