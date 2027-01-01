# Sprint 4 Planning Record — PropView Real Estate System

**Sprint Window:** `14 Ara 2026 – 28 Ara 2026` (2 Weeks — Completed)  
**Scrum Master:** 220315098 - Elif Yalvaç
**Product Owner:** 220316043 - Gamze Nur Asiltürk
**Sprint Goal:** Complete unit, integration, and system acceptance testing (`>=80%` coverage), resolve identified defects, verify Docker release rollback, and finalize project documentation.  
**Committed Capacity:** `23 Story Points` (5 issues — 100% Completed)

---

## Committed Sprint Backlog (`SCRUM-31` – `SCRUM-35`)

| Jira Key | Task Summary | Assignee | Story Points | Linked Req / Artifact | Status |
| :--- | :--- | :--- | :---: | :--- | :--- |
| `SCRUM-31` | Prepare Unit Test Cases | Elif | 5 | `REQ-03` – `REQ-07` | Done |
| `SCRUM-32` | Perform Integration Testing | Batu | 5 | `NFR-02`, `REQ-08` | Done |
| `SCRUM-33` | Fix Identified Bugs | Ahmet | 5 | `Defect-Log-v1` | Done |
| `SCRUM-34` | Perform System and Usability Testing | Nisa | 3 | `Acceptance-Scenarios` | Done |
| `SCRUM-35` | Prepare Final Documentation and Presentation | Gamze | 5 | `Final-Report-v1` | Done |

---

## Key Planning Decisions & Outcomes
1. **Quality Gate:** Final release tag (`v1.0.0`) verified with zero open `Critical/High` defects in `DEFECT_LOG.md` and `100%` `RealEstate.Core` line/branch coverage (`>=80%` target exceeded).
2. **Rollback Drill:** Ahmet verified container downgrade (`v1.1.0-broken` -> `v1.0.0`) with `/health` endpoint verification and documented evidence in `docs/rollback_drill_evidence_scrum_33.md`.
3. **Final Submission Package:** Gamze and Elif compiled all Jira board captures, RTM links, and acceptance logs into `docs/EVIDENCE_INDEX.md`.
