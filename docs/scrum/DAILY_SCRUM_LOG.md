# Daily Scrum Log — PropView Real Estate Appointment System

**Scrum Master:** 220315098 - Elif Yalvaç
**Team Members:** 220315048 - Ahmet Bozkurt (DevOps), 220315019 - Batuhan Biçen (Backend), 220315098 - Elif Yalvaç (SM), 220316043 - Gamze Nur Asiltürk (PO), 220316044 - Nisa Şanverdi (Frontend), 220315036 - Faruk Furkan Çiftçi (Backend), 220315061 - Mehmet Karaçelik (Frontend)
**Cadence:** Mon / Wed / Fri / Sat (15-minute async + sync standups)

---

## Sprint 1 — Core MVP & Infrastructure (`2 Kas – 16 Kas 2026`)

### 2026-11-04 (Wednesday)
- **Gamze (PO):** Completed stakeholder interview notes (`Aegean Prime Realty`) and drafted initial User & System Requirements in `docs/product/SRS.md` (`SCRUM-5`).
- **Elif (SM):** Initialized Jira Scrum board (`SCRUM-6`), configured DoD, and started TDD unit tests for adjacent time-slot rules (`SCRUM-12`).
- **Ahmet (DevOps):** Created GitHub repository, configured `main` branch protection, and set up initial `.github/workflows/ci.yml` (`SCRUM-7`).
- **Batu & Furuk (Backend):** Drafted UML Class and Appointment State Machine diagrams (`SCRUM-8`) and started property CRUD models (`SCRUM-10`).
- **Nisa & Mehmet (Frontend):** Drafted UML Use Case and Sequence diagrams (`SCRUM-9`) and scaffolded React + Vite project.
- **Blockers:** None.

### 2026-11-07 (Saturday)
- **Gamze (PO):** Completed `PROPOSAL.md` and `SRS.md` baseline; implemented cancellation authority unit tests (`SCRUM-13`).
- **Elif (SM):** Verified Red-Green-Refactor commits for adjacent appointments (`10:00-11:00` vs `11:00-12:00`) (`SCRUM-12`).
- **Ahmet (DevOps):** Docker Compose (`backend` + `db`) health checks verified; simulated broken CI build and fixed lint rule.
- **Batu & Furuk (Backend):** Completed property seed data (`SCRUM-10`) and core overlap detection logic (`SCRUM-11`).
- **Nisa & Mehmet (Frontend):** Implemented booking form validation (`SCRUM-14`) and status guard helpers (`SCRUM-15`) with Vitest.
- **Blockers:** CORS headers needed on .NET 9 Web API so local Vite dev server can call /api/properties; Batu configured CORS policy in Program.cs.

### 2026-11-14 (Saturday — Sprint 1 Wrap-Up)
- **All Team:** All 12 Sprint 1 issues (`SCRUM-5` through `SCRUM-16`) passed peer PR review and green CI checks. Ready for Sprint 1 Review.

---

## Sprint 2 — Backend & Database (`16 Kas – 30 Kas 2026`)

### 2026-11-18 (Wednesday)
- **Batu (Backend):** Designed relational schema relationships and constraints (`SCRUM-17`) and expanded property filtering endpoints (`SCRUM-20`).
- **Furuk (Backend):** Started user registration and login endpoint validation (`SCRUM-18`).
- **Gamze (PO):** Implemented Sprint 2 Change Challenge (`REQ-12`): routing cancellation requests `< 2 hours` before `start_time` to `PENDING_LATE_CANCEL` (`SCRUM-19`).
- **Elif (SM):** Connected appointment creation, conflict detection, and slot-release endpoints in Endpoints/AppointmentEndpoints.cs and Program.cs (`SCRUM-21`).
- **Blockers:** Timezone-naive vs timezone-aware `datetime` comparison caused `TypeError` in deadline test (`DEF-02`); resolved by normalizing timestamps.

### 2026-11-28 (Saturday — Sprint 2 Wrap-Up)
- **All Team:** All Sprint 2 backend & authorization tasks (`SCRUM-17` – `SCRUM-21`, 25 Story Points) merged to `main` with `>= 84%` test coverage.

---

## Sprint 3 — Frontend & System Integration (`30 Kas – 14 Ara 2026`)

### 2026-12-04 (Friday)
- **Nisa (Frontend):** Finalized UI wireframes (`SCRUM-26`) and built Property Listing page with city & max-price filters (`SCRUM-28`).
- **Mehmet (Frontend):** Built Appointment Status Dashboard (`SCRUM-27`) and integrated `validateBookingForm` into the booking UI (`SCRUM-29`).
- **Furuk (Backend):** Assisted frontend team with API integration and error payload formatting (`SCRUM-30`).
- **Blockers:** None.

### 2026-12-12 (Saturday — Sprint 3 Wrap-Up)
- **All Team:** Frontend–Backend integration (`SCRUM-26` – `SCRUM-30`, 25 Story Points) verified locally via Docker Compose.

---

## Sprint 4 — Testing & Deployment (`14 Ara – 28 Ara 2026` — Completed)

### 2026-12-16 (Wednesday)
- **Elif (SM):** Completed comprehensive unit and boundary test suite verification (`SCRUM-31` — Done); `RealEstate.Core` line and branch coverage confirmed at `100%`.
- **Batu (Backend):** Completed API integration and 5-thread concurrent booking stress tests (`SCRUM-32` — Done).
- **Ahmet (DevOps):** Merged defect fixes (`DEF-03`, `DEF-04`) and verified Docker release rollback (`v1.1.0-broken` -> `v1.0.0`) (`SCRUM-33` — Done).
- **Blockers:** None.

### 2026-12-23 (Wednesday)
- **Nisa & Mehmet (Frontend):** Executed end-to-end usability and acceptance scenarios (`AT-01`, `AT-02`, `AT-03`) on Docker Compose stack (`SCRUM-34` — Done).
- **Gamze (PO):** Finalized SRS traceability matrix, Evidence Index, and final presentation slides (`SCRUM-35` — Done).
- **Blockers:** None.

### 2026-12-26 (Saturday — Sprint 4 & Project Release Wrap-Up)
- **All Team:** All 5 Sprint 4 issues (`SCRUM-31` – `SCRUM-35`, 23 Story Points) verified and moved to `Done`. Release `v1.0.0` tagged on `main` with green CI checks. Ready for final submission and Sprint 4 Review.
