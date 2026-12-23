# Sprint 1 Planning Record

- **Sprint Duration:** 2 Weeks (Week 1 – Week 2)
- **Sprint Goal:** Establish core project infrastructure (Git, CI/CD, Jira, Docker), finalize initial SRS and UML models, and deliver a working MVP slice for property listing and viewing appointment booking with initial TDD cycles.
- **Team Roles:**
  - **220315048 - Ahmet Bozkurt:** DevOps + Developer
  - **220315019 - Batuhan Biçen:** Backend Developer
  - **220315098 - Elif Yalvaç:** Scrum Master + Developer
  - **220316043 - Gamze Nur Asiltürk:** Product Owner + Developer
  - **220316044 - Nisa Şanverdi:** Frontend Developer
  - **220315036 - Faruk Furkan Çiftçi:** Backend Developer
  - **220315061 - Mehmet Karaçelik:** Frontend Developer
- **Team Capacity & Cadence:** 7 developers working on university schedules; synchronized Daily Scrums conducted every Monday, Wednesday, Friday, and Saturday.

## Sprint 1 Backlog Items (Jira Board)

| Issue ID | Summary | Assignee | Story Points | Linked Req / Artifact |
| :--- | :--- | :--- | :---: | :--- |
| **RE-1** | Elicit stakeholder needs & draft initial SRS (User/System Reqs, NFRs, Decision Table) | Gamze | 5 | `SRS-v1` |
| **RE-2** | Set up Jira board, Definition of Done (DoD), and Daily Scrum / Defect Log templates | Elif | 3 | `Process-Setup` |
| **RE-3** | Configure Git repo branch protection, CI pipeline-as-code, and initial Docker setup | Ahmet | 5 | `CI-CD-v1` |
| **RE-4** | Design initial UML Class Diagram & Appointment State Machine Diagram | Batu & Furuk | 3 | `UML-Class/State` |
| **RE-5** | Design UML Use Case Diagram & 2 Sequence Diagrams (Normal + Conflict flow) | Nisa & Mehmet | 3 | `UML-UC/Seq` |
| **RE-6** | Implement Property Listing CRUD & backend data models with seed data | Batu | 5 | `REQ-01, REQ-02` |
| **RE-7** | Implement Appointment Booking & Overlap Prevention rule via TDD | Batu | 5 | `REQ-03, REQ-04` |
| **RE-8** | Implement Adjacent Appointments boundary rule (`10:00-11:00` vs `11:00-12:00`) via TDD | Elif | 5 | `REQ-05` |
| **RE-9** | Implement Cancellation Authority rule via TDD | Gamze | 3 | `REQ-06` |
| **RE-10** | Build React MVP pages for Property List & Viewing Request Form + form validation TDD | Nisa | 5 | `REQ-01, REQ-03` |
| **RE-11** | Build React MVP Appointment Status View + status transition TDD | Mehmet | 5 | `REQ-07` |
| **RE-12** | Implement Slot Release upon Cancellation rule via TDD | Furuk | 5 | `REQ-08` |
