# Software Requirements Specification

| Field | Value |
| :--- | :--- |
| Jira issue | SCRUM-5 |
| Owner | Gamze Nur Asilturk - Product Owner |
| Version | 1.1 |
| Status | Ready for team review |

## Purpose and Scope

Real Estate Site is a web application where clients can discover property listings and request viewing appointments. Property owners and real estate agents manage listings. Only the agent assigned to a viewing appointment can approve or reject the request. Administrators moderate invalid content. The MVP covers registration, authentication, property management, filtering, viewing appointments, and role-based authorization.

Favorites, maps, live messaging, online payments, AI pricing, advanced reporting, and native mobile applications are outside the MVP scope.

## Simulated Customer Profile

**Aegean Prime Realty** is a fictional real estate business that manages sale and rental listings for multiple property owners. Its current appointment process relies on phone calls and manually maintained calendars, which creates conflicting appointments and unclear cancellation ownership. The business needs a shared web system that keeps listings searchable and makes viewing appointments traceable.

## Stakeholders

| Stakeholder | Need | Expected value |
| :--- | :--- | :--- |
| Client | Find suitable listings and request a viewing | Faster property discovery and reliable booking |
| Real Estate Agent | Manage assigned listings and viewing requests | One source for listings and appointments |
| Property Owner | Manage owned listings | Control over listing information |
| Administrator | Moderate invalid listings and system access | Safer and more accurate content |

## User Requirements

| ID | User requirement |
| :--- | :--- |
| UR-01 | A visitor can register and sign in securely. |
| UR-02 | A visitor can list and filter active sale and rental properties. |
| UR-03 | A visitor can view a property's description, price, location, features, and photos. |
| UR-04 | An authorized owner or agent can create and manage a property listing. |
| UR-05 | A signed-in client can request a future viewing appointment. |
| UR-06 | A client can view and cancel their own appointment when policy permits. |
| UR-07 | Only the agent assigned to a pending viewing appointment can approve or reject it. |
| UR-08 | An administrator can deactivate invalid or inappropriate listings. |

## System Requirements

The authoritative functional requirement identifiers and priorities are maintained in [REQUIREMENTS.md](REQUIREMENTS.md). The system shall:

1. Authenticate protected operations and store no password in plain text (`REQ-01`, `REQ-02`, `NFR-02`, `NFR-03`).
2. Return active listings and support city, price, and listing-type filters (`REQ-03` - `REQ-05`).
3. Restrict listing creation and modification by role and ownership (`REQ-06` - `REQ-08`, `REQ-14`).
4. Accept future viewing requests and reject overlapping active appointments for the same property (`REQ-09`, `REQ-10`).
5. Restrict cancellation to the booking client or assigned real estate agent (`REQ-11`, `REQ-14`).
6. Allow only the authenticated agent assigned to the pending appointment to approve or reject the viewing request (`REQ-12`, `REQ-14`).
7. Provide understandable success, validation, authorization, and empty-state responses (`REQ-15`, `REQ-16`).

## Non-Functional Requirements

| ID | Requirement |
| :--- | :--- |
| NFR-01 | The interface must be usable on mobile, tablet, and desktop screens. |
| NFR-02 | Passwords must be protected with a secure password hashing algorithm. |
| NFR-03 | Authentication and authorization must protect restricted API operations. |
| NFR-04 | Required fields and user input must be validated on client and server. |
| NFR-05 | Listing and filtering operations should respond within an acceptable time under normal use. |
| NFR-06 | Changes must be developed on feature branches and reviewed through Pull Requests. |
| NFR-07 | Core business rules must be covered by automated tests and pass CI. |
| NFR-08 | The backend must use .NET Web API and the frontend must use React. |

## Viewing Request Decisions

The API must check the caller's agent role and assignment to the specific appointment for both actions. The interface must show approval and rejection controls only to that agent while the request is pending.

| Caller for a pending request | Approve or reject |
| :--- | :--- |
| Authenticated agent assigned to this appointment | Allow |
| Another agent, the client, the property owner or an administrator without that assignment | Deny with 403 Forbidden |
| Unauthenticated caller | Deny with 401 Unauthorized |

If no agent is assigned, nobody can decide the request. A denied attempt must leave the appointment unchanged. Property ownership alone grants no decision rights.

These rules cover the initial viewing request. Cancellation and the Sprint 2 late-cancellation review follow separate rules.

## Cancellation Authorization Decision Table

This table defines the SCRUM-13 ownership rule. The cancellation deadline is a separate policy and is evaluated only after authorization succeeds.

| Rule | Authenticated | Booking client | Assigned agent | Other user | Result |
| :---: | :---: | :---: | :---: | :---: | :--- |
| R1 | No | No | No | No | Deny with 401 Unauthorized |
| R2 | Yes | Yes | No | No | Allow cancellation request |
| R3 | Yes | No | Yes | No | Allow cancellation request |
| R4 | Yes | No | No | Yes | Deny with 403 Forbidden |

## Acceptance and Traceability

- Every functional requirement must be linked to at least one Jira story or technical task.
- Business rules must have automated tests before a story is accepted.
- A completed story must be demonstrated against its acceptance criteria.
- Product Owner decisions are recorded in `PRODUCT_ACCEPTANCE_LOG.md`.
- Requirement changes are recorded with their date, rationale, and backlog impact.
