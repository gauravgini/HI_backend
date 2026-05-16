using HiService.Domain.Identifiers;

namespace HiService.Application.Abstractions;

public interface IIdentifierRequestStore
{
    Task SaveAsync(IdentifierRequest request, IdentifierResponse response, CancellationToken cancellationToken);
}
