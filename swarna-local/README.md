# Swarna Local 0.1.0 · Windows x64 early access

One offline owner workspace for stock intake and printable gold estimates. This build is unsigned. Use synthetic data only. No live invoices, payments, taxes, stock disposal or customer information. Keep the app folder intact. Windows needs WebView2. The build includes the .NET runtime.

[Setup](evidence/startView.png) · [Counter](evidence/stockView.png) · [Print studio](evidence/printView.png) · [Generated quotation](evidence/quote.pdf)

## Try it

1. Launch %LOCALAPPDATA%/Programs/SwarnaLocal/0.1.0/SwarnaLocal.exe. Use a fictional shop and owner name. Create a unique passphrase of 14–128 characters. Store it separately. There is no forgotten-passphrase recovery, including for backups.
2. Receive tag SG-01, Pendant, 22K, gross 12.500 g and stone 2.500 g. Intake is permanent in this release. No adjustments or transfers yet.
3. Type SG-01 and press Enter or select + Quote. Enter 6000 for the purity-specific INR rate per gram and 100 for making per net gram. The estimate is ₹61,000 for 10.000 g. Each component rounds to nearest paise, half up, per piece. One purity per quotation. Maximum 30 unique tags. No additional fineness conversion.
4. Save and preview. Add a sample JPEG or PNG up to 1 MB and 8 megapixels, each side up to 4096 pixels. Select layout, colour, paper, signature and footer. Save the shop design. Print to PDF and check paper sizing. Select 80 mm roll in the driver for thermal printers. Reprints use saved financial lines and current branding.
5. Choose Back up and select a new .swarna file on independent media. Keep earlier copies. Only trust a success message. If an operation fails, retain the source and retry with a new destination. The current limit is 256 MiB for the database.
6. Restore only into an empty, isolated workspace with the original passphrase. Compare the last quote number, amounts, inventory count, individual tags and net weights. Keep the old writer offline. Never treat two restored copies as synchronized shops.

## Data boundaries

Shop and owner labels, item data, quotations, activity and optional design reside in the encrypted database under %LOCALAPPDATA%/SwarnaLocal/shop. Keep key.salt with ledger.db. Never manually copy an open database. No customer profile, analytics endpoint or cloud API. WebView and OS activity have not been independently audited. PDF, printer spool, original logo, OS backups and screenshots are outside database encryption.

A passphrase-derived Argon2id key opens [SQLite3 Multiple Ciphers](https://www.nuget.org/packages/SQLite3MC.PCLRaw.bundle/2.8.0) through [Microsoft.Data.Sqlite.Core](https://learn.microsoft.com/en-us/dotnet/standard/data/sqlite/encryption). Backup format 01 includes the salt, encrypted database bytes and HMAC-SHA256 under separate derived key material. Restore verifies the MAC and SQLite integrity before adopting the staged directory. Backups can be stale even if valid. No scheduled backup or freshness interlock.

One owner only. Failed login cooldown is process-local. Lock manually before leaving. Windows session lock or five minutes without a native command also trigger locking. Unsaved draft and design changes are lost on lock. No staff access, key rotation, signed installer or production privacy clearance.

## Rebuild and evidence

With .NET 10 SDK and WebView2 on Windows x64, run `dotnet restore -r win-x64 --locked-mode` then `dotnet publish -c Release --self-contained true -r win-x64 --no-restore -o ./dist` here. Run SwarnaLocal.exe separately with --test and --smoke. Each creates an isolated temporary synthetic workspace. The smoke test saves screenshots and a PDF in its temp folder.

Both exited 0 on the packaged build on 19 December 2026. The dependency scan returned no known vulnerable packages from the configured NuGet source. Independent security review remains open.

- POST-01 partial. Verified net weight, exact metal and making, saved estimate replay and rejection of changed request content. No sale or accounting entries.
- POST-07 partial. Confirmed duplicate tags, invalid weights, unsupported precision and mixed purity rejection.
- PRIV-01 partial. Direct inventory operations blocked while locked. Staff and export roles remain open.
- REC-02 partial. Correct password reopen, wrong password rejection, modified archive rejection, isolated restore, restored quote equality and existing destination refusal. No physical USB or timed spare test.
- LOCAL-01 partial. Native desktop exercised from setup to rendered PDF with synthetic logo. No cold boot with network disabled, physical peripherals, 4 GB qualification or fiscal approval.

Remaining gates are tracked in [the acceptance register](../docs/erp/ACCEPTANCE.md). Production release remains on hold.
