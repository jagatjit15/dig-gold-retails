# Engineering contracts

Proposed behavior for SwarnaERP. ENTERPRISE_PLAN.md owns product decisions and sequencing. These contracts describe the target, not existing guarantees. Apply only the sections relevant to a task.

## PLAN — ownership and scope

One local operating database per shop. Named users share a laptop by shift. Shop is the accounting boundary. A branch is a location. A device is a writer only after explicit activation. A customer is optional until an approved policy or requested service requires details. Version a requirement before changing an issued document. Map proposals to the workflow catalogue and one or more test IDs.

Every ticket identifies actor, trigger, authority, input units, validation, resulting records, rejected cases, replay behavior, displayed states, migration and evidence. A pending business rule blocks only the affected posting path. No statutory threshold comes from a developer default.

## POST — sale and settlement

1. Quote snapshots rate ID, effective interval, purity basis, unit, source, piece versions, making method, authorized discount, tax policy and rounding policy. Expired or changed terms require a fresh preview and cashier confirmation. A draft issues no number.
2. Use integer paise at rest for settled INR, integer milligrams for metal and separate declared units for stones. Use scaled decimals for rates and exact intermediate math. Disallow negative net weight, unknown units, nonfinite values and unsupported precision. Convert a per-10-g rate once. Apply fineness once only when converting a fine-metal rate. Never discount a purity-specific rate by purity again.
3. Base metal value = net grams × applicable price per gram. Making is one of per-gram, percentage of specified base or flat. Persist base, stone components, wastage basis, discounts, tax components, policy order and signed rounding delta. Allocate residual paise by stable line order under approved policy. Returns use original allocations. Old gold has its own lot, valuation and payable. Never silently subtract exchange credit from the taxable base.
4. Scope uniqueness to shop, operation and durable request ID. Store a canonical fingerprint including actor, ordered line IDs, quantities, price versions and tender references. Authenticate and authorize receipt access before replay. Same key and content returns the committed result even after stock changes. Changed payload conflicts. Retry an unknown outcome with the original key. A new key still cannot sell a sold piece.
5. Validate effective cash aggregation, identity evidence, required e-invoice confirmation and authorized overrides on the trusted command path. Recheck inside the write boundary. No external calls under database locks. When external registration needs a document number, use a separately approved pending-document lifecycle and series reconciliation before enabling that workflow.
6. Local uses one short serialized transaction. Cloud uses stable row-lock order and uniqueness constraints. Atomically claim versions, increment the per-shop/year/series counter, create immutable invoice and lines, exchange receipt, movement, journal, tender allocations, audit, request result and durable outbox. Failure rolls all back. Finalize exactly once before dispatch. Reprints reference the same number and are marked copies. Record a void or credit against the original, never delete an issued invoice.
7. Payments have independent attempt IDs and unique provider event references. Pending or ambiguous confirmation goes to reconciliation. If charged but posting fails, preserve evidence, match or authorize a refund before retry. A notification or printer failure cannot change paid status. Reconcile the shift against drawer counts, external settlements and unmatched attempts.

### Synthetic example for computation tests

A 12.500 g piece contains 2.500 g stone. Its purity-specific price is ₹6,000/g and making is ₹100/g net. Expect ₹60,000 metal and ₹1,000 making before other components. For a **fictional** ₹600 output tax and ₹10,000 exchange credit, settle ₹51,600 externally. Debit customer receivable ₹61,600 and credit revenue ₹61,000 and tax payable ₹600. Debit old-metal inventory ₹10,000 and credit exchange payable ₹10,000. Debit exchange payable ₹10,000 and clearing ₹51,600, credit receivable ₹61,600. Separately debit cost of goods sold and credit piece inventory at the recorded carrying cost. CA approves actual accounts and treatments.

## STOCK — physical custody

Tagged piece transitions from received to inspected to available, then reserved or sold. Quarantine on disputed purity, damaged return or missing evidence. A reservation records expiry, release and actor. A sale verifies ownership and reservation again. Returns enter inspection before resale. Never edit an issued tag to represent a different piece.

A movement names source, destination, owner, custodian, location, metal, purity, gross and net weights, fine equivalent, unit, timestamp, operator and reason. Lot split or merge retains parent IDs. Inputs equal outputs plus authorized loss and measured residual at declared precision. Report rounding residual separately. Count at a snapshot, replay intervening moves, investigate differences and require separate adjustment approval where staffing allows.

Repair intake creates customer custody, documented condition, sealed package ID, due date and a receipt. Issue to worker with signed handoff, record added and recovered material separately, reconcile and verify claimant at pickup. Missing property freezes release and creates an incident. Customer property cannot be invoiced as store stock. Transfers move through dispatch, transit, partial receipt and variance resolution, with exactly one physical custodian per unit.

## LOCAL — Windows boundary

Trusted commands own authorizations and persistence. The WebView receives explicit operations and typed results, never arbitrary filesystem or SQL access. Bundle UI locally, restrict navigation and capabilities, validate print templates and accept only approved peripheral configurations. Keep OS secrets separate from portable recovery keys. Store mutable data outside the installation directory with restricted access. Handle second launch, full disk, sleep, incorrect date and daylight-independent business date. Persist UTC event time plus shop-local business date and fiscal period. Never silently reopen a closed period.

Onboarding order is compatibility check, signature and licence, owner recovery, shop settings, CA profile, encrypted backup test, printer calibration, opening count, signed opening balances and first shift. Offline updates verify publisher and version before migration. If unavailable, retain the last working version and show the support deadline. Uninstall preserves business data unless separately requested.

## REC — loss and migration

The shop owner or a named recovery delegate authorizes reopening in writing after reconciliation and old-writer retirement. Support records evidence but cannot authorize reopening alone. Invoke the CA-approved series procedure for missing documents. Use the shop's signed recovery targets, or report the provisional 15-minute RPO and 2-hour RTO separately when no agreement is available.

Record last protected commit ID, sequence high-water marks, schema and app version, attachment manifest, integrity verification and independent media identity. Protect backup keys separately from the laptop and USB. A live file copy of a database with uncheckpointed writes is insufficient. Use a consistent snapshot supported by the database and verify by opening an isolated restore.

Measure lost committed work from independent receipts and backup evidence. Report elapsed time since last protected commit separately from number of missing transactions. Laptop plus connected drive loss has a different objective from laptop-only loss. Count recovery time until checkout is reconciled and usable. A database opening successfully alone is insufficient.

Restore on an isolated target with dispatch disabled. Verify key, version, totals, outstanding tenders, pending effects and last issued numbers against independent records. Do not resend a receipt or charge by default. Quarantine gaps, reconstruct with approval and preserve original identifiers. Confirm retiring the old writer before sign-off. If the source can still issue offline, do not assert remote revocation. Refer to ENTERPRISE_PLAN.md for cutover and rollback.

## PRIV — data boundaries

Authorize each command and record scope using current membership. Deny missing scope. Separate public product photos from private custody images. No PAN, payment credentials or customer contact in public labels, diagnostics, analytics, QR lookup payloads or AI requests. Use an opaque tag reference. Record reason and actor for sensitive reads, masked exports, approvals, privilege changes and support access. Never copy secret values into audit diffs.

Maintain a processing register with field, purpose, owner, basis, collection point, reader, processor, region, retention event, legal hold, deletion method and backup behavior. Restore must reapply prior restrictions and deletion decisions. Reject expired support grants. A local administrator controlling a device remains a residual risk. Local audit records alone cannot prove immunity to device rollback.

## PHONE — optional hosted SKU

Sign in, choose authorized shop, scan with permission or type tag, review status and last refresh, request quote and submit online. Distinguish searching, unknown tag, denied, reserved, offline draft, stale price, pending confirmation, posted and failed states. Camera denial never blocks typed input. A lost device loses session access at server revocation. Minimize offline data because remote wipe cannot be assumed. On reconnect verify actor, device, branch, inventory version and terms. Conflict requires explicit review. A different shop cannot see the old draft.

## QA — proof

Use isolated synthetic databases, deterministic clocks and simulated providers. Unit tests cover calculations and transitions. Integration tests exercise the actual engine and transaction rollback. UI tests cover keyboard and permission states. Physical tests cover power, scanners, scale, printer and USB. Attach revision, environment, fixture, expected, observed, duration, redacted evidence and limitations. Re-run failures after a fix. Do not infer a hardware pass from simulation.
