# Preview 01 evidence | 19 December 2026

Decision — continue with both native candidates until a comparable release build and a real shop hardware trial. Hold live deployment. Source in local-lab is uncommitted. Existing application untouched.

Windows x64 build 26300, about 8 GB installed memory, WebView2 present. Installed print drivers were virtual. Tests used synthetic data on local storage. Both candidates share the same schema, price rule, design and HTML. C# is .NET 10 self-contained Release with SQLite package 3.53.3. Rust is Tauri 2 with rusqlite 0.44 bundled SQLite 3.55.0, dev dependencies and optimized application crate. No production speed comparison is justified by these small differences.

Each --bench run seeded 50,000 available pieces and 100,000 stub invoices, then 1,000 indexed lookups and 100 individual one-piece sales. Commit timing includes fetching the receipt. Identical request replay verified separately. P95 uses nearest rank. No scan device, UI, printer or network latency included.

| Candidate | Seed ms | Lookup p95 µs | Sale p95 µs |
| --- | --- | --- | --- |
| Rust | 336 / 381 / 424 | 24 / 26 / 21 | 1831 / 1809 / 1883 |
| C# | 592 / 284 / 246 | 44 / 26 / 23 | 1865 / 1385 / 1897 |

## Evidence and limitations

- Both --smoke runs passed on in-memory synthetic data. Desktop bridge, duplicate scan handler, confirm, sale, sold status, receipt lookup, settings save/read, generated PNG logo decode, receipt rendering and history count exercised. The C# PDF was parsed as one page with the expected total and embedded graphical object. Manual design review, logo file chooser, thermal roll pagination and physical printer failures remain unverified.
- py test_contract.py -v passed five cases against Python SQLite 3.50.4 on the same SQL. POST-02 one concurrent winner, POST-04 replay and conflict with immutable line data, malformed tags rejected. POST-03 partial evidence covers failure at the last write. REC-01 process exit before and after commit passed. Process termination does not establish physical power-loss durability.
- C# --vault-test passed synthetic encrypted round trip, wrong key and modified bytes. REC-02 remains open for actual USB, recovery time and spare laptop drill. REC-03 freshness blocking is absent.
- Dependency check on the .NET project reported no known vulnerable packages from NuGet after the explicit SQLite override. No complete supply-chain or Rust security audit. Coding Agent supplied a generic test plan. No shop data was provided.
- LOCAL-01, LOCAL-02 and LOCAL-04 incomplete. No disconnected cold boot, startup or memory profile, 4 GB test, installer, single-writer device enforcement, scale or physical scanner test. No fiscal or privacy approval, authentication, encrypted primary database, tax, old gold, full cost journal, refunds, payment integration or shift close. All other release scenarios remain unverified.

## Next controlled trials

1. Engineering builds both optimized release versions with matched SQLite versions and instruments cold launch to first usable scan plus working sets of the host and WebView children. Repeat for one hour on 4 GB with network disabled.
2. Shop owner validates keyboard shortcuts, logo quality, localized fonts, receipts, printer reconnect, paper widths and changeover with sample documents. Collect no personal records.
3. Engineering and support add local login, permissions, storage protection, independent backup freshness and restore. Confirm protected commit IDs and recovery targets with shop owner before a live pilot.
4. Finance and product approve calculation fixtures, repair scope and legal rules before any real posting. See the [acceptance register](../docs/erp/ACCEPTANCE.md).

## Reviewed open-source components

[Tauri](https://github.com/tauri-apps/tauri), [rusqlite](https://github.com/rusqlite/rusqlite), [SQLite](https://www.sqlite.org/backup.html) and [Microsoft.Data.Sqlite](https://learn.microsoft.com/en-us/dotnet/standard/data/sqlite/backup). Windows WebView2 is a platform dependency. A managed snapshot API is the next step for live backups. This prototype only copies closed databases.