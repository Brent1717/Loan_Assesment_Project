# Loan servicer transfers - implementation plan

## Status and scope

Phases 1-7 are complete for `net10.0`. The Release build had no warnings or
errors, all six xUnit tests passed, and the frontend build and lint passed.
Both Release HTTP responses and both built browser tables matched Sections 2
and 3: 8 rows and 72 balance cells per dataset, with 64 populated source cells
and 21 populated allocation cells. The root endpoint returned `Hello World!`,
and Release print mode matched Section 3 exactly and exited without starting
HTTP. Both built tables scrolled within their containers at 360 px. Loading,
errors, empty results, and zero versus blank were verified in Phase 6.

Use the agreed `net10.0` scope for the initial build. The assessment's .NET 6/7/8
compatibility requirement is deferred and not satisfied. Do not install another
SDK or change the framework scope without separate approval.

Use the hardcoded sample from the [assessment brief](./sit-assessment%20%281%29%20%281%29.pdf).
Do not add runtime PDF parsing, a database, a broker, a durable queue, or a
background worker.

## 1. Allocation rule

Each input row is an ownership change and repeats the loan's monthly RPB history.
Group rows by loan in first-seen order and sort each loan's rows by start date.
For each row, retain balances where `start month <= period < next row's start
month`. The incoming owner receives the transfer month, even for a mid-month
transfer. The last row has no upper bound; do not generate future balances.

Preserve every ownership row, including empty windows and both Originator C
windows for M345678. Empty input produces no rows. Exclude periods before the
first ownership start. Missing balances stay absent; real zeroes and decimal
values are retained. Do not mutate the input rows, their order, or their balance
dictionaries. Display periods newest first.

The supplied sample is trusted. Strict period validation and handling same-month
transfers or conflicting repeated histories are out of scope. Do not silently
invent precedence or reconciliation rules if that scope changes.

### Allocator pseudocode

This describes the algorithm used by `OwnershipAllocator.Allocate`.

```text
result = empty list
for each loan group, in order of first appearance in the input:
    rows = a copy of the group's rows sorted by start date ascending
    for i from 0 to rows.count - 1:
        current = rows[i]
        start = year(current.startDate) * 100 + month(current.startDate)
        end = month key of rows[i + 1].startDate, or no bound if i is last
        retained = new empty dictionary
        for each (period, balance) in current.balances:
            if start <= period and (end has no bound or period < end):
                copy (period, balance) into retained
        append a copy of current with balances replaced by retained to result
return result
```

Use the next row **for the same loan**, not the next row in the original input
or the next distinct owner. Filter the current row's own balance dictionary;
do not combine histories or create entries for missing months. Append the row
even if `retained` is empty. Period sorting belongs to presentation, not
allocation. For example, M345678's first Originator C row keeps September and
October 2019; November goes to Servicer E; February 2020 goes to the separate
second Originator C row.

## 2. PDF input

The PDF uses `dd/MM/yyyy`; the tables here use `yyyy-MM-dd`. A dash means no
balance, not zero. M345678's September balance is 10,000: the PDF wraps the last
digit onto the next line.

| Loan | Start date | Owner | f202004 | f202003 | f202002 | f202001 | f201912 | f201911 | f201910 | f201909 | f201908 |
|---|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| A123456 | 2019-08-01 | Originator A | 1,000 | 2,000 | 3,000 | 4,000 | 5,000 | 6,000 | 7,000 | 8,000 | 4,500 |
| A123456 | 2019-09-01 | Servicer A | 1,000 | 2,000 | 3,000 | 4,000 | 5,000 | 6,000 | 7,000 | 8,000 | 4,500 |
| A123456 | 2019-12-01 | Servicer B | 1,000 | 2,000 | 3,000 | 4,000 | 5,000 | 6,000 | 7,000 | 8,000 | 4,500 |
| A123456 | 2020-02-01 | Servicer C | 1,000 | 2,000 | 3,000 | 4,000 | 5,000 | 6,000 | 7,000 | 8,000 | 4,500 |
| H789012 | 2020-01-01 | Originator B | 5,000 | 6,000 | 7,000 | 8,000 | - | - | - | - | - |
| M345678 | 2019-09-01 | Originator C | 3,000 | 4,000 | 5,000 | 6,000 | 7,000 | 8,000 | 9,000 | 10,000 | - |
| M345678 | 2019-11-01 | Servicer E | 3,000 | 4,000 | 5,000 | 6,000 | 7,000 | 8,000 | 9,000 | 10,000 | - |
| M345678 | 2020-02-01 | Originator C | 3,000 | 4,000 | 5,000 | 6,000 | 7,000 | 8,000 | 9,000 | 10,000 | - |

## 3. Expected output

| Loan | Start date | Owner | f202004 | f202003 | f202002 | f202001 | f201912 | f201911 | f201910 | f201909 | f201908 |
|---|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| A123456 | 2019-08-01 | Originator A | - | - | - | - | - | - | - | - | 4,500 |
| A123456 | 2019-09-01 | Servicer A | - | - | - | - | - | 6,000 | 7,000 | 8,000 | - |
| A123456 | 2019-12-01 | Servicer B | - | - | - | 4,000 | 5,000 | - | - | - | - |
| A123456 | 2020-02-01 | Servicer C | 1,000 | 2,000 | 3,000 | - | - | - | - | - | - |
| H789012 | 2020-01-01 | Originator B | 5,000 | 6,000 | 7,000 | 8,000 | - | - | - | - | - |
| M345678 | 2019-09-01 | Originator C | - | - | - | - | - | - | 9,000 | 10,000 | - |
| M345678 | 2019-11-01 | Servicer E | - | - | - | 6,000 | 7,000 | 8,000 | - | - | - |
| M345678 | 2020-02-01 | Originator C | 3,000 | 4,000 | 5,000 | - | - | - | - | - | - |

Verify all **8 rows and 21 populated balance cells**, exactly one allocation per
supplied loan-period balance, and every row's identity, date, owner, period keys,
values, and missing cells. Counts alone are not enough. RPB is a monthly
snapshot; do not sum balances across periods as a current outstanding balance.

## 4. Proposed solution

Create a traditional `LoanTransfers.sln` and four backend projects:

| Project | Responsibility | Project references |
|---|---|---|
| `Loans.Domain.Core` | Ownership record, period helpers, data/allocation/publisher interfaces, and event records. No package dependencies. | None |
| `Loans.Domain.Logic` | Allocator and ownership event handler. | Core |
| `Loans.Api` | Host, dependency registration, controllers, DTOs, sample source, publisher, in-memory store, and console printer. | Core, Logic |
| `Loans.Tests` | Focused xUnit tests for allocation, event flow, and presentation. | Core, Logic, API |

Create `loans-ui` as a Vite 6, React, and TypeScript app. It communicates with the
backend over HTTP only. The development proxy sends `/api` to
`http://localhost:5000`.

Use `DateOnly` internally, `yyyymm` integer month keys (`f201908` becomes
`201908`), and `decimal` balances. Keep models and events as records, nullable
reference types enabled, and namespaces file-scoped.

### Event publish flow

Core defines `OwnershipDataReceived` (source rows), `OwnershipAllocated`
(allocated rows), and `IOwnershipEventPublisher` with two typed `Publish`
overloads. Logic owns the handler; the API owns the publisher implementation
and the singleton in-memory store. Dispatch is synchronous: each arrow below
is an ordinary in-process call.

```text
API startup loads rows from the sample source
  -> publisher.Publish(OwnershipDataReceived(rows))
     -> handler.Handle(received)
        -> allocator.Allocate(received rows)
        <- allocated rows
     <- handler returns OwnershipAllocated(allocated rows)
     -> publisher.Publish(OwnershipAllocated)
        -> store.Save(completion event)
API startup continues to print or serve HTTP only after publication returns
```

The handler returns the completion event; it does not publish it or write to
the store. The publisher invokes the completion overload only after the
handler succeeds. If allocation throws, let the exception propagate: do not
publish completion or overwrite the last successful result. A read before
the first successful completion fails explicitly. A successful empty batch
does publish completion and replaces the previous result with an empty one.

### HTTP, console, and UI

1. Thin controllers expose `GET /api/ownership` for the source rows and
   `GET /api/allocations` for the stored result. Neither endpoint reallocates or
   changes state. Expose `GET /` with `Hello World!`.
2. Both data responses contain `periods` (distinct `yyyymm` integers, descending)
   and `rows` (`loanId`, `startDate`, `owner`, `balances`). Dates are ISO
   `yyyy-MM-dd` strings. Balances have month-string keys such as `"201908"` and
   numeric values. Omit missing balances.
3. `--print` uses the same startup flow and prints a tab-separated table with
   descending `fyyyymm` columns, invariant-culture balances, and blank missing
   cells. It exits without starting HTTP.
4. React fetches and displays both datasets using a shared table, without
   allocating. Validate HTTP status and response shape and show loading and
   error states. Keep ISO dates as strings, render missing balances as blank and
   genuine zeroes as `0`, and allow horizontal scrolling on small screens.

## 5. Implementation phases

| Phase | Work | Verification |
|---|---|---|
| **1. Setup** | Create the solution and four `net10.0` projects from scratch; wire project references. | Build and run the test project. No tests at this stage is not proof of allocation correctness. |
| **2. Domain and sample** | Add the ownership model, period helpers, data/allocation interfaces, hardcoded sample source, and allocator. The assistant must not write or change `OwnershipAllocator.Allocate` unless explicitly asked. | Build and run available tests; check the sample against Section 2 and allocation against Section 3. |
| **3. Allocation tests** | Assert exact PDF output using independent literal expectations. Cover unsorted and interleaved loans, transfer and year boundaries, returning owners, missing versus zero and fractional balances, empty windows and input, and non-mutation. | Verify Section 3 cell by cell and confirm the original input remains unchanged. |
| **4. Events** | Add the typed in-process events, Logic handler, publisher, and in-memory result store. | Check successful processing, explicit reads before completion, failure without result replacement, and a successful empty batch. |
| **5. API and console** | Wire startup and add controllers, response mapping, and print mode. | Check exact HTTP shapes, PDF rows and values, root text, and console output. Verify print mode starts no HTTP listener. |
| **6. React** | Scaffold the UI, configure the proxy, and display both datasets with explicit states. | Run UI build and lint. Check exact sample values, loading/errors, empty results, zero versus blank, and small-screen scrolling in a browser. |
| **7. Final verification** | Run the Release build and tests, then check the API, console, and built UI together. Record actual results and any remaining gaps. | Compare every row, period, and cell with Sections 2 and 3. Do not claim .NET 6/7/8 compatibility. |

Follow one agreed phase at a time. After each implementation phase, build, run
tests, summarise in fewer than five lines, and stop for review. Never change test
expectations to make a test pass; report the failure and stop. Agree on any
additional NuGet or npm packages before adding them.

## 6. Test breakdown

Keep the automated suite to six focused xUnit tests. Group closely related
assertions in the same scenario rather than writing a test for every rule.

| Phase | Scenario | What to verify |
|---|---|---|
| 3 | Exact PDF allocation | Run the hardcoded sample. Compare every row, date, owner, period key, and value against the independently transcribed table in Section 3: 8 rows, 21 populated cells, and both Originator C windows. |
| 3 | Incoming owner gets the transfer month | Use one loan with two owners and shared December (`100`) and January (`80`) balances. The first owner starts December 1 and the next takes over January 15. Assert that the first owner gets only December and the incoming owner gets only January. |
| 3 | Empty allocator input | Return no rows. |
| 4 | Successful publication and store lifecycle | A read before publication fails explicitly. Publish a non-empty batch and verify that the allocated result is stored. Then publish an empty batch and verify it replaces the result with a valid empty allocation. |
| 4 | Allocation failure after a success | Make the allocator fail on the next publication. Verify the exception reaches the caller and the store still contains the previous successful result. |
| 5 | Response mapping and printed table | Use a small allocated result with a missing cell, zero, and a fractional value. Verify descending periods, ISO dates, numeric balances and omitted missing keys in the response, and descending `fyyyymm` headers, blank missing cells, and invariant-culture numbers in the tab-separated output. |

Use manual checks for the running app; no extra test framework is needed:

- **API:** Compare both endpoints' actual JSON shape and exact values against
  Sections 2 and 3. Verify `GET /` returns `Hello World!`.
- **Console:** Run `--print`, compare the complete table with Section 3, and
  verify the process exits without starting an HTTP listener.
- **Browser:** Compare both tables with the sample. Use browser request controls
  or fixtures to check loading, errors, empty results, and zero versus blank.
  Check that the table scrolls within a narrow viewport.

## 7. Commands to run once the relevant projects exist

From the solution root:

```powershell
dotnet build
dotnet test
dotnet run --project Loans.Api --no-launch-profile --urls http://localhost:5000
dotnet run --project Loans.Api --no-launch-profile -- --print
```

For the frontend, from the solution root:

```powershell
Set-Location .\loans-ui
npm run build
npm run lint
npm run dev
```
