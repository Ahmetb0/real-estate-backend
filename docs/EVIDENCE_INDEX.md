# Master Evidence Index — Real Estate Backend (`real-estate-backend`)

**Repository:** `Ahmetb0/real-estate-backend`  
**Tech Stack:** C# / .NET 9.0 (`RealEstate.Core`, `RealEstate.Api`, `RealEstate.Tests` — xUnit + EF Core SQLite + Docker Compose + GitHub Actions)  
**Purpose:** Single master traceability index for Software Engineering rubric evaluation (maintained collaboratively by DevOps and Scrum Master).

---

## 1. Master Evidence Matrix (Repository, DevOps, CI/CD, TDD & Delivery)

| Area | Evidence Item | File / Artifact Path | Commit / PR / Tag Reference | Status / Verification Notes |
| :--- | :--- | :--- | :--- | :--- |
| **Repository & Toolchain** | Project Overview & Team Roles | `README.md`, `docs/product/TEAM_ROLES.md` | Existing repository baseline | Lists team roster, technology stack, and links to PO and process docs. |
| **Repository & Toolchain** | Toolchain Integration Matrix & Diagram | `docs/toolchain/toolchain.md`, `docs/toolchain/toolchain-integration.png` | Existing repository baseline | Maps Jira, GitHub, .NET CLI/xUnit, Vite/Vitest, GitHub Actions, and Docker. |
| **Repository & Toolchain** | Definition of Done & PR Template | `docs/DEFINITION_OF_DONE.md`, `.github/pull_request_template.md` | Existing repository baseline | Defines PR review, test pass, CI green check, and documentation gates. |
| **CI/CD & Branch Protection** | Backend CI & Release-Gate Pipeline | `.github/workflows/ci.yml` | `[PASTE REAL OUTPUT HERE]` | Runs `Build & Test` (coverage + TRX with `if: always()`) and gated `Package & Container Smoke Test` (`needs: build-and-test`, triggered on `main` and `v*` tags). |
| **CI/CD & Branch Protection** | CI Red/Green Revision Evidence | `docs/ci-evidence.md` | RED: `44444f1`, GREEN: `af66717` | CI Run URLs: `[PASTE REAL OUTPUT HERE]` |
| **CI/CD & Branch Protection** | Branch Protection & Peer Review Evidence | `docs/evidence/pr1_batuhan_approved_merged_1.jpeg`, `pr1_batuhan_approved_merged_2.jpeg`, `pr1_batuhan_approved_merged_3.png` | PR `#1` (Approved & merged by Batuhan Biçen) | Enforces approving review and CI status checks before merging to `main`. |
| **TDD Evidence** | Cancellation Deadline Boundary TDD Cycle (Red → Green → Refactor) | `docs/tdd-cancellation-deadline.md`, `src/RealEstate.Core/CancellationPolicy.cs`, `tests/RealEstate.Tests/CancellationDeadlineTests.cs` | RED: `44444f1`, GREEN: `af66717`, REFACTOR: `d74f039` | Deterministic `IClock`-based 24-hour cancellation deadline rule with boundary tests. |
| **TDD Evidence** | Adjacent Appointment Conflict TDD Cycle (`SCRUM-12` / `REQ-05`) | `tests/RealEstate.Tests/AppointmentConflictTests.cs`, `docs/evidence/tdd_red_ci.PNG`, `docs/evidence/tdd_green_ci.PNG` | RED: `2658a16`, GREEN: `386baee`, PR `#1` | Verified adjacent, overlapping, cancelled, and invalid interval cases (detailed in Section 2). |
| **Packaging & Delivery** | Containerization, Compose & SQLite Persistence | `Dockerfile`, `.dockerignore`, `docker-compose.yml`, `src/RealEstate.Api/Persistence/` | `[PASTE REAL OUTPUT HERE]` | Multi-stage .NET 9.0 image, named volume `realestate_data:/app/data`, `/health` check, repeatable synthetic seed data, and configurable CORS. |
| **Packaging & Delivery** | Integration Tests (`/health`, Seed Idempotency & CORS) | `tests/RealEstate.Tests/HealthEndpointTests.cs`, `tests/RealEstate.Tests/CorsTests.cs` | `[PASTE REAL OUTPUT HERE]` | Automated `WebApplicationFactory` verification of `/health`, SQLite seeding, and `Access-Control-Allow-Origin`. |
| **Operations & Setup** | Independent Setup & Recovery Guide | `SETUP.md`, `scripts/reset-db.sh`, `scripts/reset-db.ps1`, `src/RealEstate.Api/appsettings.Example.json` | `[PASTE REAL OUTPUT HERE]` | Covers prerequisites, local run/test, Docker Compose, `/health` curl check, data reset, and rollback. |
| **Operations & Setup** | Independent Setup Verification Record | `docs/independent-setup-evidence.md` | `[PASTE REAL OUTPUT HERE]` | To be completed by a non-DevOps teammate following `SETUP.md`. |
| **Operations & Setup** | Rollback & SQLite Recovery Rehearsal | `docs/rollback-evidence.md` | `[PASTE REAL OUTPUT HERE]` | Rehearsal template for rolling back Docker image tags while preserving/recovering `realestate_data`. |
| **Product Governance** | Product Owner Evidence Index | `docs/product/PO_EVIDENCE_INDEX.md` | Existing repository baseline | Links Product Vision, MVP Scope, Requirements, Backlog, and Acceptance Log. |

---

## 2. Detailed TDD & CI/CD Evidence Matrix (`SCRUM-12`)

**Feature / Story:** `SCRUM-12` — Adjacent Viewing Appointment Boundary Validation (`REQ-05`)  
**Author / Assignee:** 220315098 - Elif Yalvaç (`@elifyalvac`)  
**Peer Reviewer & Merger:** 220315019 - Batuhan Biçen  
**Pull Request:** `#1` — `feat(SCRUM-12): Implement adjacent appointments rule & TDD tests` (Status: **Merged** into `main`)

| Evidence ID | Rubric Criterion | Artifact / Screenshot File | Commit / PR Reference | Verification Summary |
| :--- | :--- | :--- | :--- | :--- |
| **EV-01** | **TDD — RED Phase** (Failing Test First) | `docs/evidence/tdd_red_ci.PNG`, `docs/evidence/tdd_red_test_evidence_in_cmd.PNG` | Commit `2658a16` (`test(SCRUM-12)`) | Added unit tests in `tests/RealEstate.Tests/AppointmentConflictTests.cs` before implementing `AppointmentScheduler`. GitHub Actions (`Backend CI / build-and-test`) failed as expected. |
| **EV-02** | **TDD — GREEN Phase** (Minimal Passing Implementation) | `docs/evidence/tdd_green_ci.PNG`, `docs/evidence/tdd_green_test_evidence_in_cmd.PNG` | Commit `386baee` (`feat(SCRUM-12)`) | Implemented `AppointmentScheduler.HasTimeConflict` using strict interval inequality (`newStart < slot.EndTime && newEnd > slot.StartTime`). GitHub Actions passed. |
| **EV-03** | **TDD Commit Chronology** | `docs/evidence/pr1_commits.PNG` | PR `#1` (`Commits` tab) | Demonstrates strict `test(SCRUM-12)` -> `feat(SCRUM-12)` commit sequence on feature branch `feature/SCRUM-12-adjacent-appointments`. |
| **EV-04** | **Branch Protection & Peer Code Review** | `docs/evidence/pr1_batuhan_approved_merged_1.jpeg` – `_3.png` | PR `#1` (`Conversation` / `Files changed`) | Enforced `At least 1 approving review is required` rule. Peer reviewer Batuhan reviewed `Files changed`, submitted an Approve review, and merged PR `#1` into `main`. |

---

## 3. Scrum Process Artifacts

| Artifact | Repository Path | Scope |
| :--- | :--- | :--- |
| **Sprint 1–4 Planning Records** | `docs/scrum/SPRINT_1_PLANNING.md` – `SPRINT_4_PLANNING.md` | Sprint goals, backlog items (`SCRUM-12`), story points, and acceptance criteria. |
| **Sprint Boards & Completion Screenshots** | `docs/evidence/sprint1*.PNG` – `docs/evidence/sprint4*.PNG` | Jira sprint planning, board progress, and sprint completion evidence. |
| **Daily Scrum Log** | `docs/scrum/DAILY_SCRUM_LOG.md` | Daily progress updates, blockers, and coordination across backend (`Ahmetb0/real-estate-backend`) and frontend (`Ahmetb0/real-estate-frontend`). |
| **Defect Log** | `docs/scrum/DEFECT_LOG.md` | Boundary condition defect analysis for back-to-back appointment slots (e.g., `10:00–11:00` and `11:00–12:00`). |
| **Sprint Retrospective Log** | `docs/scrum/RETROSPECTIVE_LOG.md` | Team reflection on TDD discipline, CI automation, and PR review workflow. |

---

## 4. Upcoming Milestones & Release Traceability Placeholders

*(To be populated by the Scrum Master and DevOps as sprints close and release tags are published.)*

| Milestone / Release | Git Tag | Commit SHA | CI Run URL | Evidence / Notes |
| :--- | :--- | :--- | :--- | :--- |
| **Sprint 2 Review & Demo** | `[PASTE REAL OUTPUT HERE]` | `[PASTE REAL OUTPUT HERE]` | `[PASTE REAL OUTPUT HERE]` | `[PASTE REAL OUTPUT HERE]` |
| **Sprint 3 Review & Demo** | `[PASTE REAL OUTPUT HERE]` | `[PASTE REAL OUTPUT HERE]` | `[PASTE REAL OUTPUT HERE]` | `[PASTE REAL OUTPUT HERE]` |
| **Pre-Release / Rollback Baseline** | `v0.1.0` | `[PASTE REAL OUTPUT HERE]` | `[PASTE REAL OUTPUT HERE]` | Linked to `docs/rollback-evidence.md` |
| **Final Production Release** | `v1.0.0` | `[PASTE REAL OUTPUT HERE]` | `[PASTE REAL OUTPUT HERE]` | Final tagged release after all acceptance criteria & DoD pass |

---

## 5. Verification Checklist

- [x] `tests/RealEstate.Tests/AppointmentConflictTests.cs` covers adjacent after (`11:00–12:00`), adjacent before (`09:00–10:00`), overlapping (`10:30–11:30`), cancelled slot, and invalid interval (`EndTime <= StartTime`) cases.
- [x] GitHub Actions `Backend CI / build-and-test` verified both RED (`2658a16`) and GREEN (`386baee`) commits for `SCRUM-12`.
- [x] PR `#1` approved by Batuhan Biçen and merged into `main`.
- [ ] Real CI run URLs for updated `Build & Test` and `Package & Container Smoke Test` recorded.
- [ ] Independent setup verification completed in `docs/independent-setup-evidence.md`.
- [ ] Rollback rehearsal completed in `docs/rollback-evidence.md`.
- [ ] Final release tag `v1.0.0` published and verified.
