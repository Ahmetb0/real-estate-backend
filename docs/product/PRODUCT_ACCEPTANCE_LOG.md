# Product Acceptance Log

| Field | Value |
| :--- | :--- |
| Record owner | 220316043 - Gamze Nur Asiltürk - Product Owner |
| Created | 15.12.2026 |
| Last updated | 01.01.2027 |

This table is evidence of the Product Owner's acceptance decisions. Each row was added after the working feature or release was reviewed and its acceptance criteria were checked.

| Date | Sprint | Issue / Story | Demo / evidence link | Acceptance criteria result | PO decision | Comment |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| 01.01.2027 | Sprint 1-2 | SCRUM-11..13, SCRUM-16..21 (core rules, authentication, listing and appointment API, REQ-12 late cancellation) | Tags `v0.1.1`, `v0.2.0`, `v0.3.0`; PR #1, #5, #9, #10, #12-#17, #20 | The overlap, adjacent slot, cancelled slot release (DEF-03), PBKDF2 sign-in and 2-hour late cancellation rules passed all xUnit tests. | Accepted | The core backend rules (100% Core coverage) and the basic API flows meet expectations. |
| 01.01.2027 | Sprint 3-4 | SCRUM-26..35 (React UI, E2E integration, AT-01..AT-03, rollback and clean-slate setup) | Tag `v1.0.0` (`e9d9550e`); `docs/independent_setup_acceptance_evidence_scrum_34.md`, `docs/rollback_drill_evidence_scrum_33.md` | AT-01 (filtering), AT-02 (registration, booking, overlap), AT-03 (cancellation, late cancellation) and the rollback drill were successful. | Accepted | Docker `/health` 200 OK and the end-to-end acceptance scenarios were verified on a clean setup. |
| 01.01.2027 | Post-S4 | PR #25 (`v1.0.1`), PR #26 (`v1.1.0`), demo and audit hardening (CORS, RBAC, Admin/Agent listing creation, past date and inactive listing protection) | Backend `v1.1.0` + post-audit hardening (125 BE + 77 FE tests PASS); `DEF-05` closed | Listing creation (`POST /api/properties`), agent listing ownership (`REQ-07`), role-based appointment views, `/confirm`, `/complete`, past date (`400`) and inactive listing (`409`) protection and authentication error messages (`SCRUM-37`) were verified. | Conditionally accepted | Approved for the academic MVP demo. The remaining open items that must be aligned with the SRS (same-hour overlap on two listings of one agent, an endpoint to reject an initial request, and Admin approval authority in REQ-12) were recorded in Final Report Section 8.4 and deferred to the next iteration. |

## Recording Rule

- An issue or story ID is required.
- A link to the Pull Request, CI result, screenshot or demo video is added where possible.
- An `Accepted` decision is given when all required criteria are met.
- If a criterion is missing, the decision is recorded with its reason as `Rejected` or `Conditionally accepted`.
- New requests are not added to the acceptance record. A separate backlog item is opened.
