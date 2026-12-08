---
applyTo: "**/*.cs"
---
- File-scoped namespaces, nullable enabled, zero warnings.
- PascalCase types/methods/properties, _camelCase private fields.
- Records for immutable models; decimal for money; periods as yyyymm int.
- Domain projects must not reference ASP.NET or infrastructure types.
- Tests: Arrange/Act/Assert; expected values come from the PDF, not from the code.