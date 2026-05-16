using FluentValidation;
using HiService.Api.Middleware;
using HiService.Application.Abstractions;
using HiService.Contracts.Identifiers;
using HiService.Security;
using System.Security.Claims;

namespace HiService.Api.Endpoints;

public static class IdentifierEndpoints
{
    public static IEndpointRouteBuilder MapIdentifierEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints
            .MapGroup("/api/identifiers")
            .RequireAuthorization(AuthorizationPolicies.IdentifierSearch)
            .WithTags("Healthcare Identifiers");

        group.MapPost("/ihi/search", SearchIhiAsync)
            .WithName("SearchIhi")
            .Produces<IdentifierSearchResponse>()
            .ProducesValidationProblem();

        group.MapPost("/hpio/search", SearchHpioAsync)
            .WithName("SearchHpio")
            .Produces<IdentifierSearchResponse>()
            .ProducesValidationProblem();

        group.MapPost("/hpii/search", SearchHpiiAsync)
            .WithName("SearchHpii")
            .Produces<IdentifierSearchResponse>()
            .ProducesValidationProblem();

        return endpoints;
    }

    private static async Task<IResult> SearchIhiAsync(
        IhiSearchRequest request,
        IValidator<IhiSearchRequest> validator,
        IHiIdentifierService service,
        HttpContext httpContext,
        CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);
        var response = await service.SearchIhiAsync(request, CreateContext(httpContext), cancellationToken);
        return Results.Ok(response);
    }

    private static async Task<IResult> SearchHpioAsync(
        HpioSearchRequest request,
        IValidator<HpioSearchRequest> validator,
        IHiIdentifierService service,
        HttpContext httpContext,
        CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);
        var response = await service.SearchHpioAsync(request, CreateContext(httpContext), cancellationToken);
        return Results.Ok(response);
    }

    private static async Task<IResult> SearchHpiiAsync(
        HpiiSearchRequest request,
        IValidator<HpiiSearchRequest> validator,
        IHiIdentifierService service,
        HttpContext httpContext,
        CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);
        var response = await service.SearchHpiiAsync(request, CreateContext(httpContext), cancellationToken);
        return Results.Ok(response);
    }

    private static RequestContext CreateContext(HttpContext httpContext) =>
        new(
            httpContext.User.FindFirstValue(ClaimTypes.NameIdentifier) ?? httpContext.User.FindFirstValue("sub") ?? "anonymous",
            httpContext.User.FindFirstValue("organisation") ?? httpContext.User.FindFirstValue("org_id") ?? "unknown",
            httpContext.Items[CorrelationIdMiddleware.HeaderName]?.ToString() ?? httpContext.TraceIdentifier,
            httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown");
}
