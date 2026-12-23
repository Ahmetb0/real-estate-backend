# Sprint 2 Planning Record — PropView Real Estate System

**Sprint Window:** `16 Kas 2026 – 30 Kas 2026` (2 Weeks)  
**Scrum Master:** 220315098 - Elif Yalvaç
**Product Owner:** 220316043 - Gamze Nur Asiltürk
**Sprint Goal:** Implement relational database schema, authentication/authorization rules, full Property & Appointment management APIs, and the Sprint 2 late-cancellation approval workflow (`REQ-12`).  
**Committed Capacity:** `25 Story Points` (5 issues)

---

## Committed Sprint Backlog (`SCRUM-17` – `SCRUM-21`)

| Jira Key | Task Summary | Assignee | Story Points | Linked Req / Artifact |
| :--- | :--- | :--- | :---: | :--- |
| `SCRUM-17` | Design Database Schema and Relationships | Batu | 5 | `DB-Schema-v1` |
| `SCRUM-18` | Implement User Registration and Login | Furuk | 5 | `REQ-01`, `REQ-02` |
| `SCRUM-19` | Implement Authentication and Authorization | Gamze | 5 | `REQ-06`, `REQ-12` |
| `SCRUM-20` | Develop Property Management APIs | Batu | 5 | `REQ-01`, `REQ-02`, `REQ-11` |
| `SCRUM-21` | Develop Appointment Management APIs | Elif | 5 | `REQ-03`, `REQ-04`, `REQ-05`, `REQ-08` |

---

## Key Planning Decisions & Dependencies
1. **Sprint 2 Change Challenge (`REQ-12`):** Late cancellation attempts (`< 2 hours` before `start_time`) will transition to `PENDING_LATE_CANCEL` for agent review rather than hard-failing silently.
2. **Datetime Consistency:** All API payloads and internal clock providers will standardize ISO-8601 timestamps to prevent timezone comparison mismatches (`DEF-02`).
3. **Definition of Done Reminder:** Every PR requires at least 1 peer approval and `>=80%` automated test coverage in GitHub Actions CI.
