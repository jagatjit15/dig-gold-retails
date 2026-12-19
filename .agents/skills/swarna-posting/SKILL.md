---
name: swarna-posting
description: Review or implement SwarnaERP prices, sale posting, tender reconciliation, invoices, refunds and old gold.
---
# Ledger and checkout

Use the repository root as the base for paths. Read the POST section of docs/erp/CONTRACTS.md and the matching rows of docs/erp/ACCEPTANCE.md. Follow the requested scope. For reviews leave files unchanged.

1. Trace the UI through the authoritative command to all durable writes and print jobs. Identify currency and weight units, rounding, approved policy version and key scope. Reject floating point money and client-supplied totals. Recompute from snapshots.
2. Walk two competing sales, same-key retries before and after a crash, changed payload, partial card confirmation, printer failure and linked return. Require atomic stock, journal, number, audit and outbox. Identify the exact boundary where a failure leaves state.
3. Return a debit/credit table, stock deltas, replay outcomes and failing test cases. Flag unapproved tax assumptions.

Distinguish observed evidence from proposed tests. Never use live records for evaluation.
