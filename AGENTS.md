# Loan servicer transfers – assessment

## Problem
Each input row is an ownership change and repeats the loan's monthly RPB history.
For each loan, retain only balances where `start month <= period < next row's start month`.
The latest window is open-ended. Preserve every row, including empty windows and both
Originator C windows for M345678. Keep loans in first-seen order and ownership rows
in ascending start-date order. Display periods newest first.

The PDF sample must produce 8 rows and 21 populated balance cells. Verify exact
rows, periods, and values against the plan, not just the counts.

## Status and scope
- Phases 1 and 2 are complete. The allocator was implemented on request and verified against the expected sample output. See [IMPLEMENTATION_PLAN.md](./IMPLEMENTATION_PLAN.md) for the remaining phases and expected output.
- Assessment compatibility with .NET 6/7/8 is deferred and not satisfied. Leave target frameworks, installed SDKs, and test-package versions unchanged unless separately approved.
- Use the hardcoded PDF sample; no runtime PDF parsing, database, broker, or background worker.

## Planned solution layout
- `LoanTransfers.sln`: traditional solution containing the four backend projects.
- `Loans.Domain.Core`: ownership model, period helpers, event records, and interfaces. No project or package references.
- `Loans.Domain.Logic`: allocator and ownership event handler. References Core only.
- `Loans.Api`: startup and dependency registration, controllers, DTOs, sample source, event publisher, in-memory store, and console printer. References Core and Logic.
- `Loans.Tests`: xUnit tests for allocation, event flow, and presentation. References Core, Logic, and API.
- `loans-ui`: Vite 6, React, and TypeScript. The development proxy sends `/api` to `http://localhost:5000`.

## Required runtime behaviour
- At startup, publish `OwnershipDataReceived` from the sample source. The typed, synchronous publisher invokes the Logic handler, which calls the allocator and returns `OwnershipAllocated` for the in-memory store.
- Keep the last successful result. Reads before completion and allocation failures must surface explicitly; an allocated empty batch is valid.
- `GET /api/ownership` returns the source rows; `GET /api/allocations` returns the stored result. Controllers read and map data without reallocating. Preserve `GET /` (`Hello World!`).
- Responses contain `periods` (descending `yyyymm` integers) and `rows` (`loanId`, `startDate`, `owner`, `balances`). Use ISO `yyyy-MM-dd` dates and numeric balance values keyed by month. Missing balances stay absent, not zero.
- `--print` uses the same startup flow, prints tab-separated output with descending `fyyyymm` columns, invariant-culture values, and blank missing cells, then exits without starting HTTP.
- React displays both datasets without allocating. Keep loading and error states visible, preserve ISO dates, and render missing balances as blank and genuine zeroes as `0`.

## Conventions
- Enable nullable reference types and use file-scoped namespaces, PascalCase for types/methods/properties, `_camelCase` for private fields, and interfaces for abstractions.
- Use `DateOnly` internally, `yyyymm` integers for periods (`f201908` -> `201908`), and `decimal` for balances.
- Use records for models and events. Never mutate input rows or balance dictionaries.
- Input is the trusted sample. Strict period validation and rejection of same-month transfers or conflicting histories are out of scope.

## How to work
- Use the implementation plan as the source of truth. For new implementation work, follow one agreed phase at a time.
- After each phase: build, run tests, summarise the changes in under 5 lines, then STOP and wait.
- Keep code simple and readable; I must explain every line in an interview.
- Do NOT write or change `OwnershipAllocator.Allocate` unless I ask. I write it myself.
- Never change a test's expected values to make it pass. Report the failure and stop.
- No extra NuGet or npm packages without approval.
- If the brief is ambiguous, list the assumption instead of guessing silently.

## Commands
Once the relevant projects exist, run from the solution root:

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
