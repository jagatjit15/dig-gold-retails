# Shop operating handbook and data map

Read each row as an operator task, its durable evidence and the exception that must be recoverable. P = first Local pilot, D = decide during observation before committing scope, C = Cloud upgrade, L = later. A required D item moves into the pilot and changes the estimate. Hidden later features cannot receive real records.

| Phase | Operator action | Records and controls | Recovery or exception |
| --- | --- | --- | --- |
| P | Owner sets up shop | Legal name, registration profile, address, financial year, business date, INR, weight precision, print language and approved series | Preview synthetic invoice and back up before live mode |
| P | Owner creates staff | Named identity, role, recovery, active shifts and access history | Disable access without deleting attribution |
| P | Accountant imports opening balances | Vendor/customer references, tags, physical lots, cost, cash, open dues and journal | Dry run with row errors, balance before accepting |
| P | Owner publishes rates | Metal, purity, unit, buy and sell, source, effective window and approver | Prior rates immutable, expired rate blocks posting |
| P | Manager receives purchase | Supplier reference, invoice, tagged pieces, lot, cost, stone components, verified weights and payable journal | Reject duplicate supplier document and quarantine unknown purity |
| P | Staff prepares labels | Tag, optional hallmark reference, size, purity, weight, template version and print count | Retire damaged label, preserve tag identity, no customer data |
| P | Cashier opens shift | Till identity, float and last close | Resolve unfinished shift before new opening |
| P | Salesperson prepares quote | Manual tag or scanner, visible rate age, stone, making, tax and discount breakdown | Duplicate scan focuses existing item. Quote expiry requires reconfirmation |
| P | Cashier records old gold | Seller evidence as required, metal, stone deduction, purity, assay, valuation, consent and lot ID | Reject invalid deduction, explain changes, hold payout differences for approval |
| P | Cashier settles invoice | Linked quote, cash, card, UPI or approved exchange allocations, received cash and change | Pending attempt cannot be guessed successful. Preserve prior attempts |
| P | Cashier issues document | Immutable snapshot, template version, print or PDF destination and copy count | Failed print queued. Reprint requires original reference |
| P | Manager accepts return | Locate original line, returned quantity, reason, inspection, linked credit and refund evidence | Prevent excess quantity or refund. Put damaged piece on hold |
| P | Staff performs count | Frozen expected list, scans, unknowns, movement delta, recount and approval | Record variance, no silent write-off |
| P | Owner closes shift | Opening + cash receipts + cash in − refunds − cash out = expected drawer. Count actual, sign variance | Keep provider clearing separate. Unresolved items carry explicit case IDs |
| P | Owner reviews daily reports | Series and voids, tax components, sales by tender, purchase, exchange, cost, metal by purity, movements, backup age | Drill to source, restrict exports, show as-of timestamp |
| P | Support restores or updates | Signed package, recovery record, before and after balances, isolated proof | Freeze posting on uncertainty |
| D | Repair counter accepts customer property | Job card, condition, weight, stones, package, estimate, approval, assignments and receipt | Missing or damaged property incident, verified pickup |
| D | Worker receives material | Job, issued fine metal, expected loss, output, scrap, labour and settlement | Hold mismatched job for variance approval |
| D | Salesperson books custom order | Design reference, due date, price lock, change history, deposit liability | Approved cancellation, deposit refund or application |
| D | Manager permits customer credit | Explicit terms, limit, ageing, receipts and balance | Default off. Deny over-limit and unapproved settlements |
| D | Buyer manages loose stones | Quantity, carat, grade, certificate, parcel splits and assignment | Duplicate certificate review. Do not use metal units for stone pricing |
| C | Owner enrolls phone | Scoped identity, revocation, session list, scanner and typed search | Invalid device cannot submit, offline counts remain drafts |
| C | Manager dispatches stock | Dispatch list, destination, transit custodian, partial receipt and variance | Block double receipt or sale in transit |
| L | Accountant closes period | Trial balance, inventory valuation, outstanding advances, reconciliation and lock | Corrections via authorized adjustment with history |
| L | Owner enables catalogue or messaging | Separate public photos, consent, templates and delivery status | Withdrawal suppresses future sends, retry without duplicating invoices |
| L | Owner considers schemes, buybacks or wholesale | Separate legal and accounting review, product-specific ledger and terms | No funds collected until approved |

## Access defaults

| Role | Allow | Withhold by default |
| --- | --- | --- |
| Sales | Search, quote, permitted customer details | Cost, rates editing, tender, bulk export |
| Cashier | Own shift, approved quote, tender, restricted reprint | User management, variance approval, unrestricted refund |
| Stock operator | Intake, label, scan, count | Settlement, cost export, approving own discrepancy |
| Manager | Rates, scoped exceptions, return and variance decisions | Recovery key and administrator assignment |
| Accountant | Journal, reconciliation, permitted financial exports | Device enrollment, unlogged changes |
| Owner | Staff, policy activation, recovery, role assignment | Rewriting posted history or bypassing approved rules |
| Support | Explicit time-boxed diagnostic session | Default record access or permanent credentials |

For a sole proprietor allow one named owner to hold operational roles. Record an explicit self-approval reason and daily exception report where shop policy permits. Never invent a second approver. Block actions requiring independent approval until a separate authorized person is available.

## Logical schema and constraints

Use stable IDs across upgrades. Every operational relation includes shop scope. Keep core values in typed columns. Store historical snapshots with schema version. Index scoped foreign keys used for lookups. Confirm index selection by workload measurements.

| Group | Minimum records | Key invariants and queries |
| --- | --- | --- |
| Setup | shop, location, device, membership, role, shift, policy_version | One active writer in Local, one open shift per till, no overlapping active rate intervals for same basis |
| People | party, protected_identity, consent_event, communication_suppression | Purpose-specific access. No mandatory phone for browsing. Contact matches suggest review rather than automatic merge |
| Catalogue | metal, purity, unit, category, tag, component, lot, supplier_document | Unique tag per shop, dimensions explicit, immutable source cost layers |
| Stock | custody, movement, movement_line, count_session, variance, job_card | Index piece and event sequence, guard expected version, rebuild projections from movements |
| Pricing | rate_version, quote, quote_line, override_approval | Keep calculation version and raw input units, no mutable rate joins on issued documents |
| Sales | series_counter, invoice, invoice_line, exchange_receipt, return_line | Unique shop/year/series/number, returned amount bounded by original, linked reversals |
| Money | account, journal, journal_line, payment_attempt, tender_allocation, settlement | Debits equal credits by currency, unique provider event per account, no duplicate allocations |
| Reliability | command_result, outbox, delivery_attempt, audit_event, backup_manifest, schema_version | Unique request key and event ID, monotonic sequence, pending queue indexed by state and next attempt |
| Cloud | tenant, session, device_grant, import_batch, transfer, receipt | Scope every query and file, unique source ID per import, revocation checked at submit |

## Counter experience

Keep scan input focused, support keyboard navigation and large touch targets, display units beside every number and expose warnings in text. Show rate age, open shift, printer state and backup health continuously. Use explicit Save draft, Take payment and Finalize actions. Disable repeat submission while awaiting a result. Reopen the original request after a crash. Support clear errors with preserved input, keyboard-accessible dialogs, scalable text, local-language font proofing and printed samples. Confirm actual language, paper size, label dimensions, scanner suffix, scale protocol and decimal precision during discovery.

## Data lifecycle defaults

Anonymous browsing stores no identity. Restrict evidence and repair images to their case. Keep personal data out of analytics. Delivery contact needs a chosen channel. Store marketing permission separately. Preserve required accounting snapshots under approved retention schedules. Never keep full provider credentials or card details. Have counsel assign each retention trigger, duration, hold and disposal action before collection. Include exported PDFs, printer queues, USB copies, support bundles and replacement devices in the inventory.
