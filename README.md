# Subscription Quote Demo

[![Build and self-test](https://github.com/oding-dev/subscription-quote-demo/actions/workflows/ci.yml/badge.svg)](https://github.com/oding-dev/subscription-quote-demo/actions/workflows/ci.yml)

An independent, small ASP.NET Core (.NET 8) portfolio demonstration using synthetic data. It illustrates a date-based proration rule, request validation, REST API, a basic web UI, and executable regression checks. It does not contain client code or client-specific business rules.

**Implementation status:** Successfully built and tested
locally with .NET 8. All 9 automated self-tests passed.
Manual UI calculation and cross-month validation passed.
GitHub Actions CI build and self-test workflow passed.

This is an independent portfolio demonstration using
synthetic data, not a production billing application.

## Run locally

Prerequisite: .NET 8 SDK.

```sh
dotnet build
dotnet run -- --self-test
dotnet run
```

Open the local URL printed by ASP.NET Core. The form submits JSON to the quote endpoint.

## Design

```mermaid
flowchart LR
    UI[Web Form] --> API[POST /api/quotes]
    API --> Rule[QuoteCalculator]
    Rule --> API
    API --> UI
```

- No database, customer identifiers, authentication, invoicing, taxes, payments, or multi-month calculations.
- The billing period is one calendar month. Start and end dates are inclusive.
- Quote = monthly rate × active days ÷ days in month, rounded to two decimal places.
- Invalid ranges or rates return HTTP 400; success returns the calculated quote in JSON.

## Request example

POST `/api/quotes` with JSON:

```json
{
  "billingMonth": "2026-01-01",
  "serviceStart": "2026-01-16",
  "serviceEnd": "2026-01-31",
  "monthlyRate": 3100
}
```

Expected result: 16 active days out of 31; quote amount 1600.00 currency units.

## Engineering notes

- Pure calculation isolated from the HTTP endpoint for simpler testing.
- Separate regression harness: nine cases for elapsed days, rounding, leap months, zero rate and validation.
- GitHub Actions workflow supplied to build and run the self-tests after repository publication.
- No dependency outside the .NET shared framework.

See [solution design](docs/SOLUTION_DESIGN.md) and [test cases](docs/TEST_CASES.md).

## Next iterations (not implemented)

PostgreSQL persistence with EF Core, authenticated role-based access, quote history, API integration tests, and containerized deployment. Implement and verify each independently before advertising them as completed.
