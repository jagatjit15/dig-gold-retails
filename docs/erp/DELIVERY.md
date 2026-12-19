# SwarnaERP development workbench

Implementation update · [Swarna Local 0.1.0](../../swarna-local/README.md) is the active Windows source for encrypted owner setup, intake, quotations and manual backup. The earlier comparison builds remain in local-lab. Use the evidence notes to distinguish partial checks from release acceptance.

Start with [the product decisions](../../ENTERPRISE_PLAN.md), [shop workflow catalogue](WORKFLOWS.md), [engineering contracts](CONTRACTS.md) and [acceptance register](ACCEPTANCE.md). The current implementation lives under nextjs-app. The desktop package, new database adapters, test suites and Cloud upgrade are proposed work.

## First implementation queue

One owner writes a change. A reviewer returns evidence and blockers. Advance after the linked checks, or document explicitly why an item is still in discovery. Dependencies below describe implementation order. Several tests require later integration before final sign-off.

| Ticket | Depends on | Work and starting point | Review |
| --- | --- | --- | --- |
| 01 Scope | — | Product observes a full shop day. Capture paper outputs without customer data, devices, connectivity, repair frequency, sole-owner exceptions and loss tolerance | PLAN-01 |
| 02 Baseline | — | Engineering inventories untracked migration, excludes secrets and generated assets, reviews nextjs-app/package.json, eslint.config.mjs and next.config.ts. Record failures before repairing checks | QA-01 |
| 03 Golden fixtures | 01,02 | Finance and engineering turn approved example documents into synthetic expected outcomes for src/lib/billing-calc.ts. Include exchange, tax allocation, discounts and returns | POST-01,07,08,10 |
| 04 Engine spike | 02,03 | Compare local storage options on target machine. Verify short write transactions, rollback injection, two connections, schema migrations and offline restore. Sign decision | POST-02,03, LOCAL-04, REC-02 |
| 05 Desktop shell | 02,04 | Extract browser-independent UI, inventory server-only dependencies, package signed desktop build, activation and recovery. Avoid exposing database handles to views | LOCAL-01,03 |
| 06 Identity | 01,05 | Replace network login dependency for Local. Review src/lib/auth.ts, add direct command scope checks and redacted diagnostics | PRIV-01,03 |
| 07 Inventory | 03,04,06 | Import synthetic stock, version locations and movements, scope reservations, label tests and count variance workflow | PLAN-02, STOCK-01,03,04 |
| 08 Checkout | 03,07 | Refactor src/app/api/bills/route.ts into transactional posting with deterministic price fixtures, idempotent replies and independent print delivery | POST-01–10, REC-01 |
| 09 Recovery | 04,05 | Build encrypted backup, freshness guard, wrong-key handling, isolated restore and writer retirement. Exercise restored accounting after 08 | REC-01–04, PRIV-02 |
| 10 Operations | 07,08,09 | Wire counter UI, old gold, returns, printer and shift reporting. If required, add repair custody before pilot | LOCAL-02, STOCK-02, QA-02 |
| 11 Pilot | 01–10 | Rehearse migration twice, sign off pre-live gates, run a supervised local shift and five balanced closes | Applicable Local rows, then QA-02 |
| 12 Cloud | 11 and demand | Plan phone roles, isolated backend, enrollment, draft conflicts, tenant restore and authorized migration | PHONE-01–03, PRIV-04, REC-05 |

## Using the two development plugins

**Coding Agent** handles a generic technical plan for one ticket at a time. Provide the framework, risk, current tests, constraints and desired behavior. Compare returned commands to actual scripts before use. The repository owner controls edits, migrations, tests and release. Example request follows.

> Plan a TypeScript offline checkout integration test using synthetic fixtures. Exercise simultaneous purchase of one item, a lost response and printer failure. Include transaction boundaries, assertions and rollback. No production connections.

**Mobile App Builder** handles optional phone workflow specifications and screen review. Start with a static synthetic prototype only when requested. Keep the approved API and identity boundaries. No need to provision another database, upload real data or publish to develop a screen specification. Example request follows.

> Plan a camera and manual tag lookup for a shared shop phone. Show stock age, draft-only offline behavior, denied permission, a conflicting sale and revoked access. Return screen states and contract tests for the existing API.

The skills below run in Codex. Third-party tools do not automatically inherit repository instructions. Send only a sanitized task summary and public interface. Never send environment files, records, credentials, proprietary price data or customer images. An external build or deployment needs its own explicit scope.

## Skill and agent routing

| Explicit skill | Project agent | Use for |
| --- | --- | --- |
| $swarna-delivery | swarna_delivery | Ticket and scope |
| $swarna-posting | swarna_posting | Pricing, settlement and atomicity |
| $swarna-stock | swarna_stock | Movement and custody |
| $swarna-local | swarna_local | Installer and offline operation |
| $swarna-recovery | swarna_recovery | Backup, restore and migration |
| $swarna-privacy | swarna_privacy | Sensitive data, rights and authorization |
| $swarna-mobile | swarna_mobile | Shared phone workflow |
| $swarna-quality | swarna_quality | Test evidence and release decision |

Use the smallest relevant skill. Invoke an agent for independent review when requested. Example prompt follows.

> Use $swarna-posting to review ticket 08 against POST-02 through POST-05. Ask swarna_quality to independently review the evidence. Return a prioritized list with file locations. Do not edit.

For repeated work cache only non-sensitive fixture versions and decision IDs. Keep tool context to the relevant files. Reuse approved calculations across views. Avoid extra agents for trivial changes. Agent instructions are behavioral guidance, not security isolation.

## Ticket and evidence template

- Ticket, SKU, operator, owner, reviewer, dependencies and excluded work
- Trigger, inputs with units, state before and after, permissions and policy version
- Success path, empty state, invalid input, interrupted action, duplicate, denied and retry
- Files and interfaces affected, schema and data impact, reversible checkpoint
- Acceptance IDs, fixture, revision, environment, exact command, expected and actual
- Open findings by severity, owner, fix, retest evidence and residual risk
- Decision to hold or release, signatories, support owner and rollback window

## Release and support

Stop on data loss, duplicate posting, unexplained balance, unauthorized access, unrecoverable backup or failed mandatory compliance gate. Preserve redacted evidence, halt affected writes, protect source media and designate an incident lead. Review notification duties with counsel. Recover on a spare, reconcile, document owner approval and monitor the next close. Prioritize failed peripherals with safe workarounds below financial and privacy incidents. Keep a versioned installer, matching schema recovery package, signed release notes, owner recovery card and printable offline support instructions for each released version.

Open decisions include pilot hardware, acceptable outage loss, pricing and maintenance entitlement, printer and scale models, shop languages, tax approval, repair scope and Cloud demand. Use the stage budget in ENTERPRISE_PLAN.md. Re-estimate after observation and engine measurements.
