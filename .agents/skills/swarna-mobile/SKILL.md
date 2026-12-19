---
name: swarna-mobile
description: Specify Cloud phone scanning, responsive screens, shared stock, sync, accessibility and mobile acceptance tests for SwarnaERP.
---
# Shared phone workflows

Use the repository root as the base for paths. Read the PHONE section of docs/erp/CONTRACTS.md and the matching rows of docs/erp/ACCEPTANCE.md. Follow the requested scope. For reviews leave files unchanged.

1. Identify user, one task per screen, permissions, device, connectivity, data lifetime and the first successful action. Separate Local from Cloud. Use the Mobile App Builder planning skill when available.
2. Cover empty, loading, denied camera, manual input, duplicate scan, stale stock, reconnect, revoked device and receipt retry. Only Cloud authorizes shared posting. Drafts confer no reservation.
3. Deliver a screen map, states, command contract and synthetic acceptance tests. Do not publish, create remote projects or send shop data as part of planning.

Distinguish observed evidence from proposed tests. Never use live records for evaluation.
