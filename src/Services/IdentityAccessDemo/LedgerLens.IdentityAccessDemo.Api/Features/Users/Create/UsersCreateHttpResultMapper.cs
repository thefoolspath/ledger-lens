using LedgerLens.IdentityAccessDemo.Application.Features.Users.Create;
using LedgerLens.ServiceDefaults;

namespace LedgerLens.IdentityAccessDemo.Api.Features.Users.Create;

public static class UsersCreateHttpResultMapper
{
    public static async Task<IResult> MapAsync(UsersCreateResult result, HttpContext context,
        IdentityDemoProblemFactory problems)
    {
        if (result is { User: { } user, Failure: null })
            return ApiResults.Created(context, $"/v1/users/get-one/{user.Id}", user);

        if (result is { User: null, Failure: { } failure })
        {
            var (status, code, field) = failure switch
            {
                UsersCreateFailure.InvalidRequest =>
                    (StatusCodes.Status400BadRequest, IdentityDemoErrorCodes.InvalidRequest, "request"),
                UsersCreateFailure.EmailAlreadyExists =>
                    (StatusCodes.Status409Conflict, UsersCreateErrorCodes.EmailAlreadyExists, (string?)null),
                UsersCreateFailure.RequestIdConflict =>
                    (StatusCodes.Status409Conflict, UsersCreateErrorCodes.RequestIdConflict, (string?)null),
                _ => throw new InvalidOperationException("Unknown UsersCreate failure."),
            };
            return await problems.CreateAsync(context, status, code, field);
        }

        throw new InvalidOperationException("UsersCreate returned an invalid result.");
    }
}
