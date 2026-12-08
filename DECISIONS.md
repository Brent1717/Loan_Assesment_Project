# Decisions

## 1. Periods as yyyymm integers
Comparison is plain integer comparison and works across year boundaries. Parsed once at the edge.

## 2. Synchronous, in-process events
Deterministic, easy to test, no startup race. The trade-off is no buffering or retry.
In production the publisher becomes SNS/SQS; the handler and allocator don't change.

## 3. Allocate once at startup, store in memory
The data is a fixed sample. GET only reads; restarting recalculates.

## 4. Missing balance is not zero
Blank and 0 mean different things in finance, so missing keys stay missing all the way to the UI.

## 5. Tests assert PDF values, not code output
Expected values were transcribed from the brief so the tests can catch a wrong allocator.

## 6. .NET 10
The invitation asks for .NET 6 or later. DTOs use ISO date strings so the code stays .NET 6-friendly.