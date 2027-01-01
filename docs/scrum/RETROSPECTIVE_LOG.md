# Sprint Review & Retrospective Log — PropView

**Facilitator:** 220315098 - Elif Yalvaç (Scrum Master)
**Participants:** 220315048 - Ahmet Bozkurt, 220315019 - Batuhan Biçen, 220315098 - Elif Yalvaç, 220316043 - Gamze Nur Asiltürk, 220316044 - Nisa Şanverdi, 220315036 - Faruk Furkan Çiftçi, 220315061 - Mehmet Karaçelik

---

## Sprint 1 Review & Retrospective (`2026-11-15`)
- **Completed Scope:** 12 / 12 tasks (`52 Story Points`) — `SCRUM-5` to `SCRUM-16`.
- **Increment Demonstrated:** GitHub CI pipeline with `>=80%` coverage gate, Docker Compose setup, SRS v1.0, UML diagrams, and core TDD domain rules (adjacent slots, cancellation authority, 2-hour cutoff).
- **What Went Well:**
  - Strict module ownership prevented merge conflicts across the 7-person team.
  - Writing Red-Green-Refactor tests first caught the adjacent boundary bug (`DEF-01`) immediately.
- **What Didn't Go Well:**
  - Early PRs lacked a standardized checklist, causing minor formatting mismatches between backend and frontend JSON payloads.
- **Concrete Action Items for Sprint 2:**
  1. Enforce `.github/pull_request_template.md` requiring linked Jira ID and test evidence on every PR *(Owner: Elif)*.
  2. Standardize ISO-8601 datetime handling across .NET 9 DTOs and React forms *(Owner: Batu & Mehmet)*.

---

## Sprint 2 Review & Retrospective (`2026-11-30`)
- **Completed Scope:** 5 / 5 tasks (`25 Story Points`) — `SCRUM-17` to `SCRUM-21`.
- **Increment Demonstrated:** Relational database schema, authentication/authorization rules, full Property CRUD API, Appointment management APIs, and Sprint 2 Change Challenge (`PENDING_LATE_CANCEL` approval flow).
- **What Went Well:**
  - Injectable clock abstraction (`IClock` / `TimeProvider`) kept deadline boundary tests 100% deterministic in CI.
  - Thread-level booking lock passed 5-worker concurrent stress testing with zero double-bookings.
- **What Didn't Go Well:**
  - Cancelled appointments initially remained in the active conflict query (`DEF-03`).
- **Concrete Action Items for Sprint 3:**
  1. Add explicit status-filtering tests (`CANCELLED`, `COMPLETED`) to every scheduling query *(Owner: Furuk)*.
  2. Align frontend status badges and action buttons with backend terminal states *(Owner: Nisa & Mehmet)*.

---

## Sprint 3 Review & Retrospective (`2026-12-13`)
- **Completed Scope:** 5 / 5 tasks (`25 Story Points`) — `SCRUM-26` to `SCRUM-30`.
- **Increment Demonstrated:** Complete React MVP integrated with .NET 9 Web API backend (`Properties` listing/filter, `Viewing Request` form with validation, `Appointment Status` dashboard with cancel button guards).
- **What Went Well:**
  - Frontend Vitest unit tests caught empty date-input edge cases (`DEF-04`) before manual QA.
- **What Didn't Go Well:**
  - Documentation traceability links needed updating after Sprint 2/3 issue keys were finalized.
- **Concrete Action Items for Sprint 4:**
  1. Complete full system acceptance runs (`AT-01` – `AT-03`) and Docker rollback drill (`SCRUM-33`, `SCRUM-34`) *(Owner: Ahmet & Nisa)*.
  2. Finalize `EVIDENCE_INDEX.md` and presentation slides (`SCRUM-35`) *(Owner: Gamze & Elif)*.

---

## Sprint 4 Review & Final Project Retrospective (`2026-12-28`)
- **Completed Scope:** 5 / 5 tasks (`23 Story Points`) — `SCRUM-31` to `SCRUM-35` (**Cumulative Total: 27 / 27 issues, 125 Story Points Completed**).
- **Increment Demonstrated:** Production-ready `v1.0.0` release verified with `100%` `RealEstate.Core` line and branch coverage (`>=80%` target exceeded), zero open defects (`DEF-01` through `DEF-04` closed), verified Docker rollback procedure, full system acceptance scenarios (`AT-01` – `AT-03`), and complete Requirements Traceability Matrix (`EVIDENCE_INDEX.md`).
- **What Went Well:**
  - Disciplined Red-Green-Refactor TDD across all 7 team members kept regression defects near zero during final integration.
  - Automated CI gates (`Oxlint` + `dotnet test --collect:"XPlat Code Coverage"` + `Vitest` + Docker build) prevented broken merges onto `main`.
- **Lessons Learned (Project Wrap-Up):**
  - Defining clear domain boundary tests (adjacent time intervals and exact 2-hour cancellation cutoffs) early in Sprint 1 saved significant rework during Sprint 3 & 4 system testing.
