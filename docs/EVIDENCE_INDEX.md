# Final Evidence Index & Traceability Summary — PropView

**Project:** Topic 13 — Real Estate Site (*PropView: Real Estate Appointment & Listing System*)  
**Team:** Gamze (PO), Elif (SM), Ahmet (DevOps), Batu & Furuk (Backend), Nisa & Mehmet (Frontend)  

---

## 1. Deliverable & Artifact Checklist

| Criterion / Artifact | Repository Location | Responsible Owner(s) | Status |
| :--- | :--- | :--- | :--- |
| **Project Proposal** | `docs/PROPOSAL.md` | Gamze | Completed |
| **SRS v1.0 (Stakeholders, Reqs, NFRs, Forms, Decision Table)** | `docs/SRS.md` | Gamze | Completed |
| **UML Diagrams (Class, State, Use Case, 2x Sequence)** | `docs/uml/UML_CLASS_AND_STATE.md`, `docs/uml/UML_USE_CASE_AND_SEQUENCE.md` | Batu, Furuk, Nisa, Mehmet | Completed |
| **Scrum Process Logs (DoD, Daily, Defect, Retro)** | `docs/DEFINITION_OF_DONE.md`, `docs/scrum/*.md` | Elif | Completed |
| **CI/CD Pipeline-as-Code & Coverage Gate (>=80%)** | `.github/workflows/ci.yml` | Ahmet | Completed |
| **Containerization & Rollback Guide** | `Dockerfile`, `docker-compose.yml`, `docs/README_SETUP_AND_ROLLBACK.md` | Ahmet | Completed |
| **Backend Domain & API Implementation** | `app/main.py`, `app/services/*.py` | Batu, Furuk, Elif, Gamze, Ahmet | Completed |
| **Frontend React MVP & Validation Guards** | `frontend/src/App.jsx`, `frontend/src/utils/*.js` | Nisa, Mehmet | Completed |
| **Automated Unit, TDD & Integration Tests** | `tests/*.py`, `frontend/src/utils/frontend_tdd.test.js` | All 7 Members | Completed |
| **Acceptance Test Scenarios** | `docs/testing/ACCEPTANCE_SCENARIOS.md` | Nisa, Mehmet | Completed |

---

## 2. End-to-End Requirements Traceability Matrix (RTM)

| Req ID | Requirement Summary | Jira Issue(s) | Implementation File | Automated Test File |
| :--- | :--- | :--- | :--- | :--- |
| **REQ-01, REQ-02** | Property Listing CRUD & Filtering | `SCRUM-10`, `SCRUM-20`, `SCRUM-28` | `app/main.py`, `app/services/booking_service.py` | `tests/test_booking_and_integration.py` |
| **REQ-03, REQ-04** | Viewing Request & Overlap Prevention | `SCRUM-11`, `SCRUM-21`, `SCRUM-29` | `app/services/booking_service.py`, `bookingValidation.js` | `tests/test_booking_and_integration.py`, `frontend_tdd.test.js` |
| **REQ-05** | Adjacent Appointments (`10:00-11:00` & `11:00-12:00`) | `SCRUM-12`, `SCRUM-21` | `app/services/scheduling.py` | `tests/test_appointment_conflict.py` |
| **REQ-06** | Cancellation Authority (Client or Assigned Agent) | `SCRUM-13`, `SCRUM-19` | `app/services/cancellation.py` | `tests/test_cancellation_auth.py` |
| **REQ-07** | 2-Hour Cancellation Deadline Boundary | `SCRUM-7`, `SCRUM-19` | `app/services/cancellation_deadline.py` | `tests/test_cancellation_deadline.py` |
| **REQ-08** | Immediate Slot Release on Cancellation | `SCRUM-16`, `SCRUM-21` | `app/services/booking_service.py` | `tests/test_booking_and_integration.py` |
| **REQ-09, REQ-10** | Appointment Status Lifecycle & Dashboard Guards | `SCRUM-15`, `SCRUM-27` | `appointmentStatusGuard.js`, `app/main.py` | `frontend_tdd.test.js` |
| **NFR-02** | Concurrent Booking Double-Book Prevention | `SCRUM-32` | `app/services/booking_service.py` (`Lock`) | `tests/test_booking_and_integration.py` |

---

## 3. Team TDD Contribution Matrix (All 7 Members)

| Member | Role | Assigned TDD Feature | Test File |
| :--- | :--- | :--- | :--- |
| **Elif** | Scrum Master & Dev | Adjacent appointment boundary (`10:00-11:00` vs `11:00-12:00`) | `tests/test_appointment_conflict.py` |
| **Gamze** | Product Owner & Dev | Cancellation authority (`client_id` or `agent_id` only) | `tests/test_cancellation_auth.py` |
| **Ahmet** | DevOps & Dev | 2-hour cancellation deadline with injectable clock | `tests/test_cancellation_deadline.py` |
| **Batu** | Backend Dev | Overlap detection & 5-thread concurrent booking lock | `tests/test_booking_and_integration.py` |
| **Furuk** | Backend Dev | Immediate slot release upon cancellation | `tests/test_booking_and_integration.py` |
| **Nisa** | Frontend Dev | Booking form date/time validation rules | `frontend/src/utils/frontend_tdd.test.js` |
| **Mehmet** | Frontend Dev | Status dashboard filtering & cancel button state guard | `frontend/src/utils/frontend_tdd.test.js` |
