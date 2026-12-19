---
name: swarna-stock
description: Plan or verify SwarnaERP tag intake, lot splits, transfers, audits, repairs or karigar custody.
---
# Stock and custody

Use the repository root as the base for paths. Read the STOCK section of docs/erp/CONTRACTS.md and the matching rows of docs/erp/ACCEPTANCE.md. Follow the requested scope. For reviews leave files unchanged.

1. Identify owner, physical custodian, location, unit, purity basis and permitted transitions. Keep customer property out of saleable stock. Identify every source and destination for a split, merge or issue.
2. Balance gross, non-metal, net and fine weight separately per metal. Trace duplicate scans, stale versions, lost tags, variance approval, damage, partial receipt and reversal. Never auto-adjust a count.
3. Provide a transition table, exception queue and conservation tests with signed variance evidence.

Distinguish observed evidence from proposed tests. Never use live records for evaluation.
