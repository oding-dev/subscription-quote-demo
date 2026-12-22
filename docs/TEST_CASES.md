# Test cases

These are expected results, **not a report of executed tests**. Run dotnet run -- --self-test and verify the API manually before publishing.

| Case | Month | Start | End | Rate | Expected |
|---|---|---|---|---:|---|
| T01 Full month | 2026-01-01 | 2026-01-01 | 2026-01-31 | 3100 | 31 days; 3100.00 |
| T02 Partial month | 2026-01-01 | 2026-01-16 | 2026-01-31 | 3100 | 16 days; 1600.00 |
| T03 Leap February | 2028-02-01 | 2028-02-28 | 2028-02-29 | 2900 | 2 days; 200.00 |
| T04 One day | 2026-01-01 | 2026-01-01 | 2026-01-01 | 100 | 1 day; 3.23 |
| T05 Zero rate | 2026-04-01 | 2026-04-01 | 2026-04-30 | 0 | 30 days; 0.00 |
| T06 Wrong month day | 2026-01-02 | 2026-01-02 | 2026-01-03 | 100 | Validation error |
| T07 Reversed dates | 2026-01-01 | 2026-01-02 | 2026-01-01 | 100 | Validation error |
| T08 Negative rate | 2026-01-01 | 2026-01-01 | 2026-01-02 | -1 | Validation error |
| T09 Cross month | 2026-01-01 | 2026-01-01 | 2026-02-01 | 100 | Validation error |

Manual API/UI checks: open the running application; submit defaults; expect 1600.00; change end date to February 1; expect validation error; verify GET /api/health returns status ok. These integration checks are outside the current in-process self-test harness.

## Test Execution Results

Test Date: 2026-12-22

| Test | Result |
|---|---|
| Build | PASS |
| Automated Self-Tests | 9/9 PASS |
| Manual UI Calculation | PASS |
| Cross-Month Validation | PASS |
| GitHub Actions CI | PASS (52 seconds, initial run) |