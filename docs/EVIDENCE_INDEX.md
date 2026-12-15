# Evidence Index — Real Estate Appointment & Listing System (`SCRUM-12`)

**Repository:** `Ahmetb0/real-estate-backend`  
**Tech Stack:** C# / .NET (`RealEstate.Core`, `RealEstate.Api`, `RealEstate.Tests` — xUnit)  
**Feature / Story:** `SCRUM-12` — Adjacent Viewing Appointment Boundary Validation (`REQ-05`)  
**Author / Assignee:** 220315098 - Elif Yalvaç (`@elifyalvac`)
**Peer Reviewer & Merger:** 220315019 - Batuhan Biçen
**Pull Request:** `#1` — `feat(SCRUM-12): Implement adjacent appointments rule & TDD tests` (Status: **Merged** into `main`)

---

## 1. TDD & CI/CD Evidence Matrix

| Evidence ID | Rubric Criterion | Artifact / Screenshot File | Commit / PR Reference | Verification Summary |
| :--- | :--- | :--- | :--- | :--- |
| **EV-01** | **TDD — RED Phase** (Failing Test First) | `docs/evidence/01_tdd_red_ci.png` | Commit `2658a16` (`test(SCRUM-12)`) | Added unit tests in `tests/RealEstate.Tests/AppointmentConflictTests.cs` before implementing `AppointmentScheduler`. GitHub Actions (`Backend CI / build-and-test`) failed with red cross (`❌`) as expected. |
| **EV-02** | **TDD — GREEN Phase** (Minimal Passing Implementation) | `docs/evidence/02_tdd_green_ci.png` | Commit `386baee` (`feat(SCRUM-12)`) | Implemented `AppointmentScheduler.HasTimeConflict` in `src/RealEstate.Core/Services/AppointmentScheduler.cs` using strict interval inequality (`newStart < slot.EndTime && newEnd > slot.StartTime`). GitHub Actions passed with green check (`✅`). |
| **EV-03** | **TDD Commit Chronology** | `docs/evidence/03_pr1_commits.png` | PR `#1` (`Commits` tab) | Demonstrates strict `test(SCRUM-12)` -> `feat(SCRUM-12)` commit sequence on feature branch `feature/SCRUM-12-adjacent-appointments`. |
| **EV-04** | **Branch Protection & Peer Code Review** | `docs/evidence/04_pr1_batuhan_approved_merged.png` | PR `#1` (`Conversation` / `Files changed`) | Enforced `At least 1 approving review is required` rule. Peer reviewer **Batuhan** reviewed `Files changed`, submitted an **Approve** review, and merged PR `#1` into `main`. |

---

## 2. Scrum Process Artifacts

| Artifact | Repository Path | Scope |
| :--- | :--- | :--- |
| **Sprint 1–4 Planning Records** | `docs/scrum/SPRINT_1_PLANNING.md` – `SPRINT_4_PLANNING.md` | Sprint goals, backlog items (`SCRUM-12`), story points, and acceptance criteria. |
| **Daily Scrum Log** | `docs/scrum/DAILY_SCRUM_LOG.md` | Daily progress updates, blockers, and coordination across backend (`Ahmetb0/real-estate-backend`) and frontend (`Ahmetb0/real-estate-frontend`). |
| **Defect Log** | `docs/scrum/DEFECT_LOG.md` | Boundary condition defect analysis for back-to-back appointment slots (e.g., `10:00–11:00` and `11:00–12:00`). |
| **Sprint Retrospective Log** | `docs/scrum/RETROSPECTIVE_LOG.md` | Team reflection on TDD discipline, CI automation, and PR review workflow. |
| **Definition of Done (DoD)** | `docs/DEFINITION_OF_DONE.md` | Quality gates: xUnit test pass, CI green check, peer review approval, and documentation update. |
| **Pull Request Template** | `.github/pull_request_template.md` | Standardized PR summary, Jira/Requirement traceability, and DoD checklist. |

---

## 3. Verification Checklist

- [x] `tests/RealEstate.Tests/AppointmentConflictTests.cs` covers adjacent after (`11:00–12:00`), adjacent before (`09:00–10:00`), overlapping (`10:30–11:30`), cancelled slot, and invalid interval (`EndTime <= StartTime`) cases.
- [x] GitHub Actions `Backend CI / build-and-test` verified both RED (`2658a16`) and GREEN (`386baee`) commits.
- [x] PR `#1` approved by **Batuhan** and merged into `main`.
- [x] `docs/EVIDENCE_INDEX.md` finalized with commit hashes, PR `#1`, and reviewer attribution.
