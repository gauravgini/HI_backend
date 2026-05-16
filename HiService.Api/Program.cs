using FluentValidation;
using HiService.Api.Endpoints;
using HiService.Api.Middleware;
using HiService.Application;
using HiService.Audit;
using HiService.Contracts.Identifiers;
using HiService.Infrastructure;
using HiService.Infrastructure.Persistence;
using HiService.Integration.HIService;
using HiService.Security;
using Microsoft.EntityFrameworkCore;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((context, services, loggerConfiguration) =>
{
    loggerConfiguration
        .ReadFrom.Configuration(context.Configuration)
        .ReadFrom.Services(services)
        .Enrich.FromLogContext()
        .Enrich.WithProperty("Application", "HiService");
});

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddHiServiceIntegration(builder.Configuration);
builder.Services.AddAudit();
builder.Services.AddSecurity(builder.Configuration);

builder.Services.AddValidatorsFromAssemblyContaining<IhiSearchRequestValidator>();
builder.Services.AddHttpContextAccessor();
builder.Services.AddProblemDetails();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddHealthChecks()
    .AddDbContextCheck<HiServiceDbContext>("postgresql");

builder.Services.AddOpenTelemetry()
    .ConfigureResource(resource => resource.AddService("HiService.Api"))
    .WithTracing(tracing =>
    {
        tracing
            .AddAspNetCoreInstrumentation()
            .AddHttpClientInstrumentation()
            .AddEntityFrameworkCoreInstrumentation()
            .AddConsoleExporter();
    });

var app = builder.Build();

app.UseSerilogRequestLogging();
app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseMiddleware<CorrelationIdMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.UseMiddleware<AuditLoggingMiddleware>();

app.MapHealthChecks("/health");
app.MapIdentifierEndpoints();

app.Run();

public partial class Program;
