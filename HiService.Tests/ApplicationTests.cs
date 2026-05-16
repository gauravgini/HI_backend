using HiService.Application.Abstractions;
using HiService.Application.Identifiers;
using HiService.Contracts.Identifiers;
using HiService.Domain.Identifiers;
using Microsoft.Extensions.Logging.Abstractions;

namespace HiService.Tests;

public sealed class ApplicationTests
{
    [Fact]
    public async Task SearchIhi_persists_request_and_returns_identifier()
    {
        var store = new InMemoryStore();
        var soap = new StubSoapClient(new SoapIdentifierResult(true, "8003601234567890", "<request />", "<identifier>8003601234567890</identifier>", null, null));
        var service = new HiIdentifierService(soap, store, NullLogger<HiIdentifierService>.Instance);
        var context = new RequestContext("user-1", "org-1", "corr-1", "127.0.0.1");

        var response = await service.SearchIhiAsync(
            new IhiSearchRequest("Jane", "Citizen", new DateOnly(1980, 1, 1), "F", null, null),
            context,
            CancellationToken.None);

        Assert.True(response.Success);
        Assert.Equal("8003601234567890", response.Identifier);
        Assert.Single(store.Requests);
        Assert.Single(store.Responses);
    }

    private sealed class InMemoryStore : IIdentifierRequestStore
    {
        public List<IdentifierRequest> Requests { get; } = [];
        public List<IdentifierResponse> Responses { get; } = [];

        public Task SaveAsync(IdentifierRequest request, IdentifierResponse response, CancellationToken cancellationToken)
        {
            Requests.Add(request);
            Responses.Add(response);
            return Task.CompletedTask;
        }
    }

    private sealed class StubSoapClient : IHiSoapClient
    {
        private readonly SoapIdentifierResult _result;

        public StubSoapClient(SoapIdentifierResult result)
        {
            _result = result;
        }

        public Task<SoapIdentifierResult> SearchIhiAsync(IhiSearchRequest request, RequestContext context, CancellationToken cancellationToken) => Task.FromResult(_result);
        public Task<SoapIdentifierResult> SearchHpioAsync(HpioSearchRequest request, RequestContext context, CancellationToken cancellationToken) => Task.FromResult(_result);
        public Task<SoapIdentifierResult> SearchHpiiAsync(HpiiSearchRequest request, RequestContext context, CancellationToken cancellationToken) => Task.FromResult(_result);
    }
}
