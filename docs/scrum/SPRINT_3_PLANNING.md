# Sprint 3 Planning Record — PropView Real Estate System

**Sprint Window:** `30 Kas 2026 – 14 Ara 2026` (2 Weeks)  
**Scrum Master:** 220315098 - Elif Yalvaç
**Product Owner:** 220316043 - Gamze Nur Asiltürk
**Sprint Goal:** Build the React user interface (Property Listings, Viewing Request Form, Appointment Status Dashboard) and integrate all frontend flows with the .NET 9 Web API backend.  
**Committed Capacity:** `25 Story Points` (5 issues)

---

## Committed Sprint Backlog (`SCRUM-26` – `SCRUM-30`)

| Jira Key | Task Summary | Assignee | Story Points | Linked Req / Artifact |
| :--- | :--- | :--- | :---: | :--- |
| `SCRUM-26` | Design User Interface | Nisa | 5 | `UI-Wireframes-v1` |
| `SCRUM-27` | Develop User Dashboard | Mehmet | 5 | `REQ-07`, `REQ-10` |
| `SCRUM-28` | Develop Property Listing Pages | Nisa | 5 | `REQ-01` |
| `SCRUM-29` | Implement Appointment Booking UI | Mehmet | 5 | `REQ-03`, `REQ-04`, `REQ-05` |
| `SCRUM-30` | Integrate Frontend with Backend APIs | Furuk | 5 | `REQ-01`, `REQ-03`, `REQ-08` |

---

## Key Planning Decisions & Dependencies
1. **Frontend TDD Coverage:** Client-side validation (`bookingValidation.js`) and UI action guards (`appointmentStatusGuard.js`) will be verified with Vitest prior to API integration.
2. **Backend Dependency (`DEF-03` Fix):** Backend appointment conflict loop must exclude `CANCELLED` records so slots freed via the UI can be immediately re-booked.
3. **CORS & Local Stack:** .NET 9 CORS middleware verified against local Vite port (5173) and Docker Compose network.
