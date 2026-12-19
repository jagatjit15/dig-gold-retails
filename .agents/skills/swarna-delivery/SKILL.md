---
name: swarna-delivery
description: Break a SwarnaERP feature into scoped engineering tickets, dependencies, review assignments and release criteria.
---
# Delivery planning

Use the repository root as the base for paths. Read the PLAN section of docs/erp/CONTRACTS.md and the matching rows of docs/erp/ACCEPTANCE.md. Follow the requested scope. For reviews leave files unchanged.

1. Read ENTERPRISE_PLAN.md and identify SKU, operator, first success and excluded work. Inspect current code and migrations. Choose one vertical slice and use Coding Agent planning with only a generic task summary when appropriate.
2. Name one writer per file set, prerequisites, data changes, rollback point, acceptance IDs and effort assumptions. Separate unverified proposals from repository facts.
3. Output ordered tickets with owner, files, tests, risk and stop condition. Route only the relevant specialty.

Distinguish observed evidence from proposed tests. Never use live records for evaluation.
