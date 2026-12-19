---
name: swarna-recovery
description: Design or verify SwarnaERP USB backups, disaster recovery, migration, restore or authority handoff.
---
# Backup and recovery

Use the repository root as the base for paths. Read the REC section of docs/erp/CONTRACTS.md and the matching rows of docs/erp/ACCEPTANCE.md. Follow the requested scope. For reviews leave files unchanged.

1. Inventory database and sidecars, attachments, keys, audit head, counters, unacknowledged events and peripheral settings. Identify the writer and independent evidence of the last sale. Preserve originals. Use a disposable restore target.
2. Compare the actual last recoverable commit with the incident time and time to reconciled reopening. Test lost USB, wrong key, stale backup, issued numbers after snapshot and two writers. Do not reopen on uncertain series, ownership or payments.
3. Report recovered IDs, missing interval, RPO/RTO separately, stop conditions and who can authorize resumption.

Distinguish observed evidence from proposed tests. Never use live records for evaluation.
