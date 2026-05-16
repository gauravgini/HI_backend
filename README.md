# HI Service Integration Backend

Production-oriented ASP.NET Core 8 modular monolith for Australian Digital Health Agency Healthcare Identifiers Service integration.

## Architecture

- `HiService.Api`: REST API, middleware, Swagger, auth, health checks.
- `HiService.Application`: use cases and ports.
- `HiService.Domain`: entities and domain model.
- `HiService.Infrastructure`: EF Core PostgreSQL persistence and migrations.
- `HiService.Integration.HIService`: HI SOAP boundary, dedicated SOAP adapters, XML/XSD validation, mTLS-ready HTTP client, retry policies.
- `HiService.Security`: JWT/RBAC policies, Azure Entra ID compatible configuration.
- `HiService.Audit`: audit middleware and database sink.
- `HiService.Contracts`: REST DTOs and FluentValidation validators.
- `HiService.Tests`: unit, validation, SOAP mock, and API integration tests.

## Run locally

```powershell
docker compose up --build
```

API: `http://localhost:8080`

Swagger is enabled in `Development`: `http://localhost:8080/swagger`

## Database migrations

```powershell
dotnet ef database update --project HiService.Infrastructure --startup-project HiService.Api
```

## SOAP client generation

Place ADHA HI Service v5.0.1 WSDL/XSD files under a secured local folder, then generate typed clients into `HiService.Integration.HIService/Generated`:

```powershell
dotnet tool install --global dotnet-svcutil
dotnet-svcutil path\to\HIService.wsdl --targetFramework net8.0 --namespace "*,HiService.Integration.HIService.Generated" --outputDir HiService.Integration.HIService\Generated
```

The current integration keeps SOAP concerns in dedicated adapters:

- `HiSoapRequestAdapter`: REST DTO to SOAP envelope mapping.
- `HiSoapTransportAdapter`: HTTP SOAP transport, content types, mTLS-ready client certificate handling, and retries.
- `HiSoapResponseAdapter`: SOAP fault and identifier extraction.
- `HiXmlNamespaces`: central namespace catalog for SOAP 1.1/1.2, WS-Addressing, WS-Security, and HI v5 schemas.

This keeps the REST-to-SOAP path testable before binding to final generated WSDL clients.

## Configuration

Environment variables use ASP.NET Core double-underscore binding:

```text
ConnectionStrings__HiService
Authentication__Jwt__Authority
Authentication__Jwt__Audience
HIService__BaseUrl
HIService__ClientCertificatePath
HIService__ClientCertificatePassword
HIService__SigningCertificatePath
HIService__SigningCertificatePassword
HIService__SchemaPath
```

## Endpoints

- `POST /api/identifiers/ihi/search`
- `POST /api/identifiers/hpio/search`
- `POST /api/identifiers/hpii/search`

All identifier endpoints require JWT authentication and the `HIService.User`, `HIService.Admin`, or `hi.identifier.search` scope.

## Test

```powershell
dotnet test HiService.slnx
```

## Conformance Scaffolding

Automated HI Service v5.0.1 conformance scaffolding lives under `HiService.Tests/Conformance`.

- Scenario manifest: `Fixtures/hi-service-v5.0.1-scenarios.json`
- SoapUI mock project: `Fixtures/soapui/HI-Service-v5.0.1-mock-soapui-project.xml`
- Mock SOAP responses: `Fixtures/soapui/responses`

The supplied fixtures are synthetic placeholders. Replace them with official ADHA conformance artefacts and Services Australia NOC test data for formal submission evidence.
