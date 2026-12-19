---
name: swarna-quality
description: Qualify a SwarnaERP release or build a regression plan for a proposed ERP change.
---
# Release evidence

Use the repository root as the base for paths. Read the QA section of docs/erp/CONTRACTS.md and the matching rows of docs/erp/ACCEPTANCE.md. Follow the requested scope. For reviews leave files unchanged.

1. Map each changed behavior to an acceptance ID, test layer and observable result. Inspect actual scripts before selecting commands. Separate baseline failures from regressions.
2. Run relevant safe checks with synthetic fixtures. Include concurrency, power loss and direct authorization where applicable. Record missing OS, printer or database evidence as unverified. Never suppress checks to pass.
3. Return pass, fail or unverified per ID with revision, command and evidence. Recommend hold for unresolved critical gates.

Distinguish observed evidence from proposed tests. Never use live records for evaluation.
