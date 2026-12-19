# Acceptance register

Each row is a proposed scenario. All begin **unverified**. Keep actual evidence in a dated test report. Local release requires all applicable core scenarios. Cloud-only cases apply before upgrade. A deferred feature must be inaccessible in production.

| ID | Exercise | Observable result |
| --- | --- | --- |
| PLAN-01 | Observe exchange, repair pickup and shift close with shop owner | Scope decision, exception owners and sample documents signed off |
| PLAN-02 | Import synthetic opening data twice | Same IDs and balances, rejected rows report reasons, no duplicate tags |
| POST-01 | Run computation example in CONTRACTS | Exact paise, approved units, balanced journal including cost |
| POST-02 | Submit two keys for one piece concurrently | One invoice, one sale movement, one conflict |
| POST-03 | Inject failure after each write then retry | No partial writes or burned ordinary number, one successful retry |
| POST-04 | Drop response after commit, replay and change tender | Same receipt on replay, changed content rejected |
| POST-05 | Provider confirms twice, printer jams | One payment and invoice, tracked reprint, no second charge |
| POST-06 | Return one of two lines twice after rate change | Original allocated amount once, inspection required |
| POST-07 | Test expired rate, zero net, negative override, unsupported scale | Rejected before payment or stock change |
| POST-08 | Split cash and missing required identity through direct command | Applicable CA rules enforced below, at and above boundaries |
| POST-09 | Close year and cancel last invoice | Original retained, correct new series, no reuse |
| POST-10 | Exchange exceeds invoice or registration service unavailable | No invented negative sale or unauthorized final receipt |
| STOCK-01 | Split and recombine lots across purities | Fine weight reconciles with signed loss and residual |
| STOCK-02 | Scan customer repair as sale and release to wrong claimant | Both denied, property still in custody |
| STOCK-03 | Duplicate audit scan with concurrent transfer | Count once with intervening move reconciled |
| STOCK-04 | Return damaged item or receive partial transfer | Disputed stock quarantined and remainder visible |
| LOCAL-01 | Install, activate, log in, sell, print and restart without network | No external dependency or lost state |
| LOCAL-02 | Unplug printer, scan twice, disconnect scale | Reprint existing invoice, one line, explicit reading error |
| LOCAL-03 | Tampered package and interrupted upgrade | Reject tampering, recover matching app and schema |
| LOCAL-04 | Load benchmark and second launch | Record p95 and memory against plan, no competing writer |
| REC-01 | Kill power after acknowledged commit and before print | Recover original receipt, no replayed charge |
| REC-02 | Restore encrypted USB on spare with wrong key then correct key | Safe rejection then complete reconciliation within agreed targets |
| REC-03 | Unplug USB and exceed protection interval | Warn and block further posting before limit, preserve read and backup |
| REC-04 | Lose laptop plus USB or corrupt latest backup | Report actual recovery gap, block unresolved numbering |
| REC-05 | Switch to Cloud and simulate rollback before and after new writes | One authority, post-switch deltas reconciled |
| PRIV-01 | Invoke restricted export directly as cashier | Denied and safely audited, no file |
| PRIV-02 | Withdraw marketing then restore older backup | Suppression survives, required records retained |
| PRIV-03 | Inspect support bundle, label, logs and audit payload | No secrets, PAN or customer contacts |
| PRIV-04 | Swap shop IDs using a reused Cloud connection | No cross-shop row, file, cached draft or event access |
| PHONE-01 | Deny camera and type tag, then disconnect | Manual path works, only draft possible |
| PHONE-02 | Change rate or sell piece elsewhere before reconnect | Review conflict and reprice, no automatic sale |
| PHONE-03 | Revoke phone before draft submission | Server refuses, protected data cleared on next contact |
| QA-01 | Run from clean working copy with locked dependencies | Record lint, types, build, tests and any bypasses independently |
| QA-02 | Reconcile five consecutive pilot closes | No unexplained cash, metal, pending payment or series differences |
