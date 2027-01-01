# Software Requirements - Real Estate Site

| Field | Value |
| :--- | :--- |
| Document owner | 220316043 - Gamze Nur Asiltürk - Product Owner |
| Last updated | 30.12.2026 |
| Version | 1.1 |
| Status | Ready for team approval |

This document defines the functional and non-functional requirements the system must meet for the MVP. Scope changes are not developed before they are added to the Product Backlog.

## Requirement Changes

**30.12.2026 - REQ-12 (US-07).** To prevent conflicting decisions on the same request, the initial approval and rejection authority was limited to the real estate agent assigned to the appointment. The US-07 acceptance criteria were updated to cover the API authorization check and the action buttons in the interface. The late cancellation rules under SCRUM-19 did not change.

## Functional Requirements

| ID | Requirement | Priority |
| :--- | :--- | :---: |
| REQ-01 | The user shall be able to register with a name, email and password. | Must |
| REQ-02 | The user shall be able to sign in to and sign out of the system. | Must |
| REQ-03 | The user shall be able to list active sale and rental listings. | Must |
| REQ-04 | The user shall be able to see a listing's description, price, location, main features and photos. | Must |
| REQ-05 | Listings shall be filterable by city, minimum and maximum price, and sale or rental type. | Must |
| REQ-06 | An authorized user shall be able to create a new listing. | Must |
| REQ-07 | A listing owner shall be able to edit and delete only their own listings. | Must |
| REQ-08 | A listing shall support a title, description, price, city, address, listing type and photo information. | Must |
| REQ-09 | A signed-in user shall be able to request an appointment to view a listing by choosing a future date and time. | Must |
| REQ-10 | The system shall prevent overlapping active appointments for the same listing. | Must |
| REQ-11 | The user shall be able to see their own appointments and cancel them under the permitted conditions. | Must |
| REQ-12 | Only the real estate agent assigned to an appointment shall be able to approve or reject that pending appointment request. | Must |
| REQ-13 | An administrator shall be able to deactivate inappropriate or invalid listings. | Should |
| REQ-14 | The user shall be able to perform only the actions permitted by their role and ownership. | Must |
| REQ-15 | The user shall be shown a clear result message for successful and failed operations. | Must |
| REQ-16 | A suitable empty state message shall be shown when listing or filtering returns no results. | Must |

## Non-Functional Requirements

| ID | Requirement | Priority |
| :--- | :--- | :---: |
| NFR-01 | The interface shall be usable on mobile, tablet and desktop screens. | Must |
| NFR-02 | Passwords shall not be stored as plain text and shall be protected with a secure password hashing algorithm. | Must |
| NFR-03 | Authentication and authorization shall be enforced on protected API operations. | Must |
| NFR-04 | Required fields and user input shall be validated on both the client and the server. | Must |
| NFR-05 | Basic listing and detail operations shall provide an acceptable response time under normal use. | Should |
| NFR-06 | Code changes shall be merged through feature branches and Pull Requests with team review. | Must |
| NFR-07 | Core business rules shall be verified with automated tests and CI checks shall pass. | Must |
| NFR-08 | The application shall be developed with .NET Web API for the backend and React for the frontend. | Must |

## Out of Scope / Next Phase

- Adding listings to favorites
- Map integration
- Live messaging
- Online payment and subscriptions
- Price estimation with artificial intelligence
- Advanced administrator reports
- Native mobile application

These items may be kept in the Product Backlog as `Should` or `Could` by team decision. They are not required for MVP acceptance.

## Requirement Acceptance Rule

- Each requirement is mapped to at least one user story or technical task.
- User story acceptance criteria are clarified before development starts.
- Completed work is demonstrated in the running application.
- The Product Owner's acceptance decision is recorded in `PRODUCT_ACCEPTANCE_LOG.md`.
- New or changed requirements are recorded with a date, a reason and their effect on the backlog.
