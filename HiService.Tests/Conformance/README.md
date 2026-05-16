# HI Service v5.0.1 Conformance Test Scaffolding

This folder contains data-driven scaffolding for ADHA HI Service Conformance Documents v5.0.1 scenarios.

The included fixtures are intentionally synthetic. Replace them with the official HI Service conformance pack, Services Australia NOC test data, and project-specific expected outcomes before formal evidence collection.

## Files

- `Fixtures/hi-service-v5.0.1-scenarios.json`: scenario manifest used by xUnit theories.
- `Fixtures/requests/*.json`: REST request DTO fixtures.
- `Fixtures/soapui/responses/*.xml`: standalone SOAP 1.2 mock responses.
- `Fixtures/soapui/HI-Service-v5.0.1-mock-soapui-project.xml`: SoapUI-compatible mock service starter project.

## Usage

1. Import the SoapUI project.
2. Replace `HIService-v5.0.1.wsdl` with the official WSDL location.
3. Add the official ADHA/Services Australia test cases to the scenario manifest.
4. Run `dotnet test HiService.slnx` in an environment with the x64 .NET 8 runtime installed.
