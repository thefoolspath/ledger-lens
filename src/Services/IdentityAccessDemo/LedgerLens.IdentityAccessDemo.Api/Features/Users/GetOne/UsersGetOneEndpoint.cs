using LedgerLens.Application.Abstractions;
using LedgerLens.IdentityAccessDemo.Application;
using LedgerLens.IdentityAccessDemo.Application.Features.Users.GetOne;
using LedgerLens.ServiceDefaults;

namespace LedgerLens.IdentityAccessDemo.Api.Features.Users.GetOne;

public static class UsersGetOneEndpoint
{
    public static RouteHandlerBuilder MapUsersGetOne(this IEndpointRouteBuilder endpoints) =>
        endpoints.MapGet("/users/get-one/{userId:guid}", async (
            Guid userId,
            HttpContext context,
            IdentityDemoProblemFactory problems,
            IQueryHandler<UsersGetOneQuery, UserView?> handler,
            CancellationToken cancellationToken) =>
        {
            var user = await handler.HandleAsync(new(userId), cancellationToken);
            return user is null
                ? await problems.CreateAsync(context, StatusCodes.Status404NotFound, UsersGetOneErrorCodes.NotFound)
                : ApiResults.Ok(context, user);
        }).WithName("UsersGetOne");
}
