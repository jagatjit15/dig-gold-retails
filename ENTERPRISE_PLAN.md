# SwarnaERP | Local and Cloud decision draft

19 December 2026 · India · Product owner accountable for scope and pilot approval

See the [development workbench](docs/erp/DELIVERY.md) for tickets, plugin handoffs, project agents, business contracts and test cases.

## Decisions requested

| Decision | Proposed default | Owner and open question | Due |
| --- | --- | --- | --- |
| First customer | One shop, one Windows laptop, no Internet dependency | Product + shop owner · Can the shop switch without repair custody and returns? | Stage 0 |
| Device budget | Qualify a 4 GB Windows 11 laptop, recommend 8 GB | Engineering · Which laptops, printers, scales and removable drives are actually present? | Stage 0 |
| Database | SQLite Local, PostgreSQL Cloud | Engineering lead · Does one engine pass both workloads at lower total cost? | End of Stage 1 |
| Recovery | At most 15 minutes lost, resume within 2 hours on a ready spare | Shop owner + support · Is any loss acceptable and who supplies the spare and recovery key? | Before live use |
| Cloud scope | Shared live stock on multiple phones, online posting | Product · Must phones sell independently when disconnected? | Before Cloud commitment |
| Release budget | Fund Local through Stage 3 separately | Sponsor · Confirm staffing, rates and compliance review costs | Stage 0 |

## Two products, one posting contract

**Local is the default.** One named shop database, one authoritative laptop, multiple named users by shift. Sales, old gold, returns, printing, login, licence verification and recovery work with networking disabled. No cloud account, telemetry or background upload required. A backup copy never becomes a second selling device.

**Cloud is an opt-in upgrade for shops with multiple phones.** A hosted API owns posting for all devices. Use managed PostgreSQL, OIDC, MFA for privileged access, tenant-scoped memberships, non-owner runtime roles without BYPASSRLS and enforced row policies. Test connection reuse, exports, queues and files across two synthetic tenants. Use an installable web client for phone scanning. Offline phones capture minimal drafts and counts only. Revalidate prices, permissions and availability at submission. Report last sync and unresolved conflicts.

**Implementation.** Reuse React views, TypeScript price calculations, validation and approved invoice fixtures. Prototype a signed Tauri/WebView2 desktop package with bundled static UI and a narrow native command interface. Port Next.js server operations explicitly. Keep Cloud on Next.js with thin handlers. Verify identical posting results across adapters with shared fixtures. Browser storage holds no authoritative ledger. No branch appliance or stock lease in Local.

## Stage 1 database decision record

Select SQLite for Local provisionally. Retire MongoDB as a posting target. Treat existing data as a read-only migration source at cutover. Standalone MongoDB lacks multi-document transactions. Compare SQLite Local plus PostgreSQL Cloud against PostgreSQL on both and one SQLite database per shop behind a single Cloud writer. Never share a database file over a network.

| Gate | Proposed pass condition and evidence |
| --- | --- |
| Memory and responsiveness | On 4 GB with 50,000 tags and 100,000 synthetic invoices, record OS baseline, peak app plus DB working set and paging over an hour. Target at most 750 MiB combined, p95 lookup under 300 ms and commit under 1 s excluding peripherals. |
| Restore and maintenance | Shop operator installs and restores offline on a clean spare without database commands, within recovery targets. Test interrupted upgrade and full disk. |
| One engine vs two | Run identical correctness tests and a ten-phone contention trial against each Cloud candidate. Compare installer size, service maintenance, isolation, failover and two years of adapter support. Prefer one engine only if it passes every required test and costs less. |
| Migration cost | Time two dry imports. Quote engineering days, downtime, reconciliation and ongoing parity tests. Require exact balances, preserved identifiers and approved downtime. |

Engineering signs measured results, chosen engines and rejected options before Stage 2. If none pass, pause and revise the hardware or scope with the owner. No silent fallback.

## Windows support and distribution

| Client | Disk and patch policy | Eligibility |
| --- | --- | --- |
| Windows 11 x64, supported release | BitLocker or Device Encryption verified, key held separately. Current security updates within 30 days, critical exceptions reviewed immediately | Target. Check compatible CPU, TPM 2.0, Secure Boot capability, SSD space and peripherals. 4 GB conditional on benchmark, 8 GB recommended |
| Windows 10 22H2 commercial ESU | Same encryption and patch checks plus valid commercial entitlement | Migration assistance only. No new live Local deployments |
| Unsupported OS, unpatched or unencrypted machine | Remediate or replace before importing personal data | Synthetic demo only |

Windows 10 standard support ended 14 October 2025. Consumer ESU through 12 October 2027 excludes commercial scenarios. Check Windows 11 eligibility before quoting a replacement. For disconnected shops, schedule technician-delivered signed OS and runtime updates.

- Ship a signed offline installer including runtime prerequisites, printer test, disk and encryption checks, owner setup and guided initial backup. Run daily operations as standard user.
- Activate with a signed shop and device licence file delivered online or by USB. Verify locally with a bundled public key. Support offline reissue after replacement, with old-device retirement recorded. Expiry must preserve backup, read and export access.
- Use local named accounts, salted Argon2id password hashes, throttling, session lock, role checks on every command and sealed offline owner recovery codes. Log resets and privileged changes. Keep licence and data recovery independent.
- Offer signed automatic updates when online and the same signed package by USB. Verify before install, finish the shift, take a verified backup and migrate atomically. On failure restore the matching app and schema before allowing new writes. Test power loss and tampered packages.

## Recovery before the first live sale

Proposed recovery point objective (RPO) is 15 minutes of committed work. Recovery time objective (RTO) is 2 hours from incident declaration to reconciled checkout on a prepared spare. Record replacement procurement separately. These are acceptance targets, not measured guarantees.

1. Use a database-consistent snapshot and encrypted incremental backups including attachments, settings, audit, invoice counters and application version. Write to an independent USB drive at least every 10 minutes. Verify readability and integrity. Show the age of the last protected commit. Block further posting before unprotected work exceeds 15 minutes. Provide a guided drive replacement flow.
2. Rotate two drives, keeping one disconnected off-site after each shift. Optionally send client-encrypted copies to owner-approved cloud storage when online. Keep the recovery secret separately under owner control. A same-disk copy cannot satisfy RPO. Loss of the laptop and attached USB can cost up to the last off-site copy, potentially a full shift. Require explicit acceptance or more frequent independent copies.
3. Before go-live and quarterly, support observes the owner restore on a clean spare without Internet. Test wrong key, corrupt newest copy and fallback. Compare tags, lots, cash, journals, last issued numbers and pending tenders to independent records. Record elapsed time, last recovered commit and actual loss. Suspend posting if numbering or ownership is uncertain. Reconcile missing sales and retire the old writer before reopening.
4. If the shop requires zero loss, require independently durable confirmation before acknowledging each sale and retest. A scheduled backup cannot provide that guarantee.

## First release

| Screen | Primary job |
| --- | --- |
| Shift | Authenticate locally, verify licence, open till and show connectivity |
| Rates | Approve versioned metal rates and validity window |
| Inventory | Receive tagged pieces and loose lots with purity, HUID where applicable, weights and location |
| Checkout | Scan, quote, apply approved making charges, exchange old gold, record tender and issue receipt |
| Invoices | Reprint, return or reverse with approval and reference to original |
| Transfers and counts | Dispatch, receive, count by mobile scan and resolve variances |
| Reconciliation | Match cash, payment settlements, metal balances, pending sales and exceptions |
| Administration | Manage roles, devices, audit review, privacy requests and exports |

First success follows opening a shift, approving rates, receiving a piece, scanning it, confirming price and tender, printing the receipt and reconciling the sale. Decide repair custody, karigar work and supplier settlement scope in discovery. Add advanced accounting integrations, catalogue and opt-in messaging after the core balances reconcile.

## Posting contract

- Shop owns legal entities, branches, users and scoped memberships. Carry shop ID through foreign keys, queues, files, exports and audit events. Keep customer contact details separate from invoice snapshots.
- Piece has one current authority, location, version and status. Track loose stock by lot and weight. Record gross, stone, net, fine metal, purity basis, rate unit, effective time and calculation policy. Use integer paise for settled INR and fixed decimal intermediates. Store the rounding breakdown and never recalculate a historical invoice with new rates.
- A sale command carries device, shift, stable request ID, actor, item versions, rate version and tender references. Check permissions and payload fingerprint. Replays return the original receipt. A changed payload under the same key is a conflict.
- In one transaction acquire the SQLite write lock or lock PostgreSQL pieces in stable order, verify ownership and availability, increment a transactional counter serialized per approved series and financial year, leaving the counter unchanged on rollback, post lines, old gold lots, stock entries, balanced journal, tender records, audit and outbox. Commit before printing. Reverse through linked entries. Test every write boundary with simulated failure.
- Model external payments as pending, confirmed, failed or refunded. Verify provider status independently, deduplicate callbacks and reconcile ambiguous outcomes before retry. Do not store card credentials. Keep printing, PDF generation and notifications retryable outside the posting transaction.

## Compliance and privacy release gates

The CA (chartered accountant) owns tax decisions. Counsel owns privacy interpretation. Engineering implements versioned rules with effective dates and records the applied version on each transaction. No unverified numeric thresholds ship. Block affected finalization if required rules are missing or stale.

| Control | Accountable owner | Evidence before live use |
| --- | --- | --- |
| Invoice series, returns and credit notes | CA | Approve financial-year boundaries, series, cancellation reports, corrections and restored-counter procedure. Test rollover and crash recovery |
| E-invoicing | CA | Document applicability by entity and transaction, registration, deadlines and outage procedure. If required confirmation cannot be obtained, hold a draft unless an approved contingency applies |
| Old gold | CA | Approve purchase vs exchange, valuation, deductions, tax treatment, seller evidence and linked receipt. Reconcile lot weight and journal |
| Cash limits | CA | Checkout command aggregates applicable linked receipts across dates, parties, transactions and split tenders under approved rules. Reject prohibited cash before posting. Test below, equal and above each boundary |
| PAN and permitted alternatives | CA + counsel | Command requires approved evidence only when applicable. Block missing evidence, mask display, restrict exports and exclude identifiers from logs. Test an exempt sale and a required case |
| Notice, choice and rights | Counsel + product | Present clear purpose and notice before collection, permit anonymous quotes, separate marketing, support withdrawal, access, correction, grievance and erasure where applicable |
| Safeguards and retention | Counsel + security lead | Approve field-level purpose, lawful basis, retention schedule, record holds, backup expiry, restore-time deletion replay, incident response and notification drills |

Plan for **13 May 2027** under the 18-month timetable in the 13 November 2025 notifications for Rules 3, 5–16, 22 and 23 and corresponding substantive Act provisions. Counsel rechecks amendments and applicability at release. Apply these controls from the first real record, including pilot imports. Keep production data out of AI prompts, logs and test fixtures. Require explicit owner permission and a time-limited audit trail for support access.

## Cloud upgrade and outage boundaries

- Rehearse with a copy first. Obtain owner authorization for hosting, review processors, region and retention, create tenant and map staff to new identities. Never upload local password hashes. Freeze Local writes, drain jobs, back up and transfer an encrypted manifest with stable record IDs and checksums.
- Import idempotently into staging. Reconcile every tag, lot, invoice, series counter, balance, attachment and pending payment. Retire Local posting, verify read-only mode and get owner sign-off before enabling Cloud. Offline copies cannot be remotely fenced with certainty. Require physical control of old installations and recovery media, block known retired devices from syncing and document residual risk.
- Before any Cloud write, disable Cloud and restore the verified original authority if cutover fails. After new writes, freeze both sides, export and reconcile deltas including invoice numbers and tenders, then activate exactly one writer. Test both paths before the first customer upgrade.
- Future disconnected multi-writer sales require separate approval. Delegate exclusive pieces and series, fence the old writer before reassignment and never reclaim on timeout. Commit sale and outbox together, replay by stable ID, detect gaps and acknowledge after central commit. A lost disk may lose unsynced sales. Keep an allocation register, account for unused blocks and voided numbers with reason and approval, never reuse issued numbers and reconcile before closing each series. No number blocks in either initial release.

## Delivery and acceptance

Illustrative sequential estimates for two full-time engineers at ₹10,000 per person-day, five days a week. Exclude hardware, signing certificates, professional review, hosting, support and contingency. Re-estimate after Stage 1. Local requires 10 weeks, 100 person-days and ₹10 lakh through Stage 3 under these assumptions.

| Stage and lead | Weeks | Person-days | Labour | Exit evidence |
| --- | ---: | ---: | ---: | --- |
| 0 · Discovery and baseline · Product | 1 | 10 | ₹1 lakh | Observe real checkout, exchange and repairs. If repairs are essential, add custody intake, receipt and verified release before pilot and re-estimate. Preserve source without secrets, restore lint and type checks, establish CI |
| 1 · Offline prototype · Engineering | 2 | 20 | ₹2 lakh | Demonstrate unplugged login, scan, atomic sale, print and restore. Two cashiers, one piece, one sale. Record database decision and benchmark results |
| 2 · Local readiness · QA + shop owner | 4 | 40 | ₹4 lakh | Test installer, licence replacement, updates, permissions, power failure, replay and migration. Pass timed restore on spare, agree recovery exposure and sign compliance matrix before any live data |
| 3 · Local pilot · Shop owner | 3 | 30 | ₹3 lakh | One Windows laptop, disconnected shift, real peripherals, daily metal and tender reconciliation. Freeze legacy writes before switch. Before new writes revert to original. After writes freeze and reconcile deltas first. Require five consecutive balanced closes |
| 4 · Optional Cloud upgrade · Engineering | 4 | 40 | ₹4 lakh | Multi-phone concurrency, isolation, tenant restore, export, deletion and both rollback drills pass. Agree Cloud recovery targets and test before customer migration |
| 5 · Cloud pilot · Operations | 2 | 20 | ₹2 lakh | Pilot one consenting multi-phone shop, validate lost-device revocation, outage drafts, incident response and twice observed peak load. Review independent security findings |

## Primary references

- [Windows 11 requirements](https://support.microsoft.com/en-us/windows/experience/compatibility/windows-11-system-requirements) and [Microsoft ESU terms](https://www.microsoft.com/en-gb/windows/extended-security-updates)
- [SQLite deployment guidance](https://www.sqlite.org/whentouse.html) and [MongoDB transaction requirements](https://www.mongodb.com/docs/manual/core/transactions-production-consideration/)
- [DPDP Act commencement](https://www.meity.gov.in/static/uploads/2025/11/c56ceae6c383460ca69577428d36828b.pdf) and [DPDP Rules](https://www.meity.gov.in/static/uploads/2025/11/53450e6e5dc0bfa85ebd78686cadad39.pdf)

## Reviewed skill candidates

- [Supabase PostgreSQL](https://github.com/supabase/agent-skills/tree/main/skills/supabase-postgres-best-practices) for schema and query review.
- [Vercel React](https://github.com/vercel-labs/agent-skills/tree/main/skills/react-best-practices) for Next.js rendering and performance.
- [Trail of Bits property-based testing](https://github.com/trailofbits/skills/tree/main/plugins/property-based-testing) for ledger invariants. Review CC BY-SA terms before adapting.

Review each skill and all scripts at a pinned commit. Evaluate in an isolated environment with synthetic fixtures and restricted network permissions. Require human approval before updates. Author internal checklists for gold pricing, tenant isolation, data minimization and outage recovery.

References include [PostgreSQL row security](https://www.postgresql.org/docs/current/ddl-rowsecurity.html), [OWASP ASVS](https://owasp.org/www-project-application-security-verification-standard/) and [India DPDP Rules 2025](https://www.meity.gov.in/static/uploads/2025/11/53450e6e5dc0bfa85ebd78686cadad39.pdf).
