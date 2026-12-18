using LedgerLens.Application.Abstractions;
using LedgerLens.IdentityAccessDemo.Domain;

namespace LedgerLens.IdentityAccessDemo.Application.Features.Users.Create;

public sealed class UsersCreateHandler(IUsersCreateStore store, TimeProvider clock)
    : ICommandHandler<UsersCreateCommand, UsersCreateResult>
{
    public async Task<UsersCreateResult> HandleAsync(UsersCreateCommand command, CancellationToken cancellationToken)
    {
        if (command.RequestId == Guid.Empty || command.RequestId.Version != 7 ||
            string.IsNullOrWhiteSpace(command.Email) || command.Email.Length > 320 ||
            !System.Net.Mail.MailAddress.TryCreate(command.Email, out var address) ||
            !string.Equals(address.Address, command.Email, StringComparison.Ordinal) ||
            !string.Equals(address.Host, "example.test", StringComparison.OrdinalIgnoreCase) ||
            string.IsNullOrWhiteSpace(command.DisplayName) || command.DisplayName.Length > 200)
            return UsersCreateResult.Failed(UsersCreateFailure.InvalidRequest);

        var user = new User(Guid.CreateVersion7(), command.Email, command.DisplayName, clock.GetUtcNow());
        var stored = await store.UsersCreateAsync(user, command.RequestId, cancellationToken);

        if (stored.Failure is { } failure)
            return UsersCreateResult.Failed(failure);

        return stored.User is { } createdUser
            ? UsersCreateResult.Succeeded(UserView.From(createdUser))
            : throw new InvalidOperationException("UsersCreate store returned an invalid result.");
    }
}
