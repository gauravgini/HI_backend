using HiService.Application.Abstractions;
using HiService.Domain.Identifiers;

namespace HiService.Infrastructure.Persistence;

public sealed class IdentifierRequestStore : IIdentifierRequestStore
{
    private readonly HiServiceDbContext _dbContext;

    public IdentifierRequestStore(HiServiceDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task SaveAsync(IdentifierRequest request, IdentifierResponse response, CancellationToken cancellationToken)
    {
        _dbContext.IdentifierRequests.Add(request);
        _dbContext.IdentifierResponses.Add(response);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
