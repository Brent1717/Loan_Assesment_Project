# Loan servicer transfers

Allocates each loan's remaining principal balance (RPB) to the owner who held it in each month.
Rule: start month <= period < next owner's start month; the latest owner is open-ended;
rows are never merged by owner (M345678 has two Originator C windows).

## Architecture
- Loans.Domain.Core: models, events, interfaces. No logic, no project references.
- Loans.Domain.Logic: OwnershipAllocator and the event handler. References Core only.
- Loans.Api: controllers, DTOs, sample data, in-process publisher, in-memory store, console printer.
- Loans.Tests: xUnit. loans-ui: Vite + React + TypeScript.
- Events are synchronous and in-process (no broker).

## Rules
- Work in small phases; after each one build, test, summarise in under 5 lines, then stop.
- Do not change OwnershipAllocator.Allocate unless asked.
- Never change a test's expected values to make it pass; report the failure.
- Never mutate input; missing balance stays missing, a real 0 stays 0.
- No new NuGet or npm packages without asking.

## Design decisions
- Read DECISIONS.md before changing architecture, events, storage, data types or the API shape.
- Don't contradict a recorded decision. If a change needs a different approach, stop and say which decision it affects.
- When I approve a new design choice, add a short entry to DECISIONS.md (what, why, trade-off).

## Commands
dotnet build · dotnet test · dotnet run --project Loans.Api -- --print · cd loans-ui && npm run dev