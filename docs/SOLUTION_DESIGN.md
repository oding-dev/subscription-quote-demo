# Solution design — independent subscription quote demo

## Objective and scope

Demonstrate full-stack delivery at small scope: convert a synthetic operational need into validation rules, a reusable calculation service, an HTTP contract, UI, and test cases. No real users or real financial records.

## Functional requirements

| ID | Requirement | Acceptance |
|---|---|---|
| FR-01 | Enter billing month, inclusive service dates and monthly rate | UI sends a JSON request to API |
| FR-02 | Validate first day of month, date ordering, same-month interval and nonnegative bounded rate | Bad input is rejected with HTTP 400 |
| FR-03 | Calculate active days and prorated quote | Calendar-month divisor, two decimal places |
| FR-04 | Display quote and active days | Form renders successful API response or error |
| FR-05 | Verify regression scenarios | Self-test exits nonzero if any case fails |

## Component responsibilities

- Static form: collects dates and rate, calls endpoint and displays result.
- HTTP API: binds JSON; delegates calculation; maps domain validation to 400.
- QuoteCalculator: validates input and computes deterministic result without persistence.
- DemoTests: independent in-process checks; no external testing packages.

## API

GET /api/health returns service status. POST /api/quotes accepts billingMonth, serviceStart, serviceEnd (ISO dates), and monthlyRate (decimal). Result includes billingMonth, daysInMonth, activeDays, monthlyRate and quoteAmount. There is no write operation.

## Constraints and exclusions

Date range lies within a single calendar month. Monthly rates 0–1,000,000,000 units accepted. Rounding is midpoint away from zero. All rules are illustrative for this standalone sample, not requirements of a real customer. Authentication, persistence, tax compliance, payment processing, deployment hardening and multi-month calculations are excluded.
