# Swarna Local | Windows checkout experiment

**Synthetic data only. No real billing or customer records.** This is an unsigned prototype for one Windows user. Never put live stock, identifiers, GST details or private images in it. No production database is read. The use of sample branding and a fixed rate is intentional.

## Walkthrough

1. Start Swarna-Rust.exe or CSharp/Swarna.exe in the local Preview-01 folder. Each has independent synthetic stock. Both use Windows WebView2. A console may remain open for diagnostics.
2. Scan or enter SG-00001. The scanner should send keyboard text and Enter. Try the same tag twice. Review a 10 g sample pendant at ₹6,000 per gram plus ₹100 per gram making. Expected demo total ₹61,000. There is no tax or actual payment.
3. Select Review cash sale and confirm. This commits the sample stock and opens the print preview. An item can only sell once per database. Pick another tag on subsequent runs.
4. In Print studio choose Heritage, Minimal or Classic, a display name, colour, footer, signature and weight options. Add a sample PNG or JPEG under 1 MB and 8 megapixels with each side at most 4096 pixels. The UI rasterizes to a small PNG. Saving replaces the single local design. Existing receipt line snapshots remain unchanged. Uploaded HTML, SVG and scripts are unsupported.
5. Choose A4, A5 or 80 mm. For thermal output select the matching roll in the printer driver. Disable browser headers and footers. Test with Print to PDF before using paper. The supplied [sample](Sample.pdf) came from the C# WebView2 integration test. No print is sent automatically.
6. Receipts lists the latest 30 sample sales and accepts a receipt number for older demo sales. If printing fails, open a copy instead of repeating checkout. The 100,000 historical fixture rows are only index load and cannot be reprinted.

## Privacy and storage

| Data | Purpose | Location and lifetime |
| --- | --- | --- |
| Synthetic pieces, cash journals, receipts and demo actor | Repeatable comparison | %LOCALAPPDATA%/SwarnaLab/rust/demo.db or dotnet/demo.db until deliberately removed |
| Optional display name, footer and raster logo | Current print design | Same settings table until replaced. Previous bytes may remain in SQLite pages or backups |
| WebView state | Local UI | User profile on disk. No app analytics or hosted API configured. WebView and OS networking have not been audited |
| PDF, print queue and recovery files | User-requested output | Outside database retention. Review operating system, removable media and printer copies separately |

The database itself is plaintext. Windows account access is the only identity boundary. No real role checks, approved taxes, legal retention, signed updates, recovery key escrow, backup schedule or activation. Avoid shared machines and cloud-synced paths. No guarantee of secure erasure. The device owner controls cleanup after closing all instances. Do not delete a production database to reset a demo.

## Recovery utility

With the lab closed, run CSharp/Swarna.exe --vault from PowerShell. Select B and give a closed demo.db path, a new encrypted destination and a unique passphrase kept separately. R restores to a new isolated path. Do not use a live path or overwrite a business database. Reject leftover WAL or journal, wrong key, tamper and existing output. Limit 64 MiB. One closed database only, no external files. AES-GCM with a fresh salt and nonce and PBKDF2-SHA256. Backups are manually triggered. Validate receipt numbers, totals and any missing interval before any recovery decision. Treat the utility as experimental.

## Reproduce from source

Windows x64, WebView2, Visual Studio C++ Build Tools with Windows SDK, stable Rust MSVC, .NET 10 SDK, Python 3 with modern SQLite. From local-lab in PowerShell run the following with these tools on PATH.

```powershell
py test_contract.py -v
dotnet publish dotnet/Swarna.csproj -r win-x64 --self-contained true -c Release -o ./dist/CSharp
./dist/CSharp/Swarna.exe --bench
./dist/CSharp/Swarna.exe --vault-test
./dist/CSharp/Swarna.exe --smoke
cargo build --manifest-path rust/Cargo.toml --locked
./rust/target/debug/swarna-lab.exe --bench
./rust/target/debug/swarna-lab.exe --smoke
```

If CARGO_TARGET_DIR is set, use its debug directory. Smoke runs use an in-memory DB. C# creates a sample PDF locally. Benchmarks use new temporary synthetic files in the app data folder. Keep the UI in ui/ identical across both hosts. Rebuild after UI edits.

## Decision boundary

This spike uses plain HTML, CSS and JavaScript to hold the frontend constant. It tests native command bridging and SQLite, without choosing the production React build or moving the Next.js code. Both adapters expose named operations with bound parameters. The schema models one fixed-price, fixed-policy synthetic shop and cash tender. A single trigger posts the request, series counter, receipt, movement snapshots, sold flags, audit and balanced cash/revenue pair with a receipt event. It is not a complete financial ledger. Authentication, authorization and versioned policy validation must precede production posting.

Read [evidence](EVIDENCE.md) and [release gates](../docs/erp/ACCEPTANCE.md) before extending.