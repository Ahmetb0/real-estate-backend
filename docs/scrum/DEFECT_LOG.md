# Defect Log — PropView Real Estate Appointment System

**Maintained by:** 220315098 - Elif Yalvaç (Scrum Master) & 220315048 - Ahmet Bozkurt (DevOps)
**Linked Jira Task:** `SCRUM-33`  

| Defect ID | Found Date | Sprint | Linked Req / Issue | Summary | Root Cause | Resolution & Regression Test | Status |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| **DEF-01** | 2026-11-08 | Sprint 1 | `REQ-05` / `SCRUM-12` | Adjacent appointments (`10:00-11:00` and `11:00-12:00`) were falsely flagged as overlapping. | Initial inequality used `<=` instead of strict `<` (`existing.start < candidate.end and candidate.start < existing.end`). | Updated interval check to strict inequality in `app/services/scheduling.py`; added boundary test in `tests/test_appointment_conflict.py`. | **Closed** |
| **DEF-02** | 2026-11-21 | Sprint 2 | `REQ-07` / `SCRUM-21` | `POST /appointments/{id}/cancel` raised `TypeError` when comparing ISO datetime strings with `datetime.now()`. | Client sent offset-aware ISO timestamp (`Z`) while `now_provider` returned naive UTC `datetime`. | Normalized incoming datetimes to UTC naive/aware consistently; added integration test in `tests/test_booking_and_integration.py`. | **Closed** |
| **DEF-03** | 2026-12-06 | Sprint 3 | `REQ-08` / `SCRUM-30` | Cancelled appointments still blocked re-booking of the same time slot in `book_viewing_appointment`. | Loop over `repo.list_appointments()` checked all records without skipping `CANCELLED` status. | Added status guard skipping `CANCELLED` and `COMPLETED` records in `app/services/booking_service.py`; verified in `test_furuk_slot_release_upon_cancellation`. | **Closed** |
| **DEF-04** | 2026-12-11 | Sprint 3 | `REQ-03` / `SCRUM-29` | React booking form allowed submitting empty `startTime` when browser date picker was cleared. | Missing null/empty check before constructing `new Date(startTime)` in `bookingValidation.js`. | Added explicit empty-string check returning `timeRange` error; covered in `frontend_tdd.test.js`. | **Closed** |
