# Product Backlog - Real Estate Site

| Field | Value |
| :--- | :--- |
| Backlog owner | 220316043 - Gamze Nur Asiltürk - Product Owner |
| Last updated | 30.12.2026 |
| Prioritization method | Must / Should / Could |
| Requirement source | [`REQUIREMENTS.md`](REQUIREMENTS.md) |

The backlog order reflects product value and technical dependencies. The top unfinished item is the first candidate.

| Order | ID | User Story | Priority | Estimate | Status |
| :---: | :--- | :--- | :---: | :---: | :--- |
| 1 | US-01 | As a visitor, I want to create an account, so that I can use listings and appointments. | Must | 5 SP | Backlog |
| 2 | US-02 | As a user, I want to sign in securely, so that I can access my account. | Must | 5 SP | Backlog |
| 3 | US-03 | As a visitor, I want to list the properties, so that I can review the available homes. | Must | 5 SP | Backlog |
| 4 | US-04 | As a visitor, I want to see listing details, so that I can decide on a property. | Must | 3 SP | Backlog |
| 5 | US-05 | As a visitor, I want to filter listings, so that I can find properties that suit my needs. | Must | 5 SP | Backlog |
| 6 | US-06 | As a listing owner, I want to add and manage listings, so that I can publish my property. | Must | 8 SP | Backlog |
| 7 | US-07 | As a user, I want to request a viewing appointment, so that I can visit the property. | Must | 8 SP | Backlog |
| 8 | US-08 | As a user, I want to save my favorite listings, so that I can compare them later. | Should | 5 SP | Backlog |
| 9 | US-09 | As an administrator, I want to manage inappropriate listings, so that I can protect the quality of the platform. | Should | 8 SP | Backlog |
| 10 | US-10 | As a user, I want to see listings on a map, so that I can search by location. | Could | 8 SP | Backlog |

## Requirements Traceability

| User Story | Related Requirements |
| :--- | :--- |
| US-01 | REQ-01, NFR-02, NFR-04 |
| US-02 | REQ-02, REQ-14, NFR-03, NFR-04 |
| US-03 | REQ-03, REQ-16, NFR-01, NFR-05 |
| US-04 | REQ-04, REQ-15, NFR-01, NFR-05 |
| US-05 | REQ-05, REQ-16, NFR-01, NFR-04 |
| US-06 | REQ-06, REQ-07, REQ-08, REQ-14, REQ-15, NFR-03, NFR-04 |
| US-07 | REQ-09, REQ-10, REQ-11, REQ-12, REQ-14, REQ-15, NFR-03, NFR-04, NFR-07 |
| US-08 | Next phase - Favorites |
| US-09 | REQ-13, REQ-14, REQ-15, NFR-03 |
| US-10 | Next phase - Map integration |

NFR-06 and NFR-08 apply to all backlog items.

## Acceptance Criteria

### US-01 - User Registration

- Email, name and password are required.
- An explanatory message is shown for an invalid email.
- A second account cannot be created with the same email.
- The user is informed after successful registration.

### US-02 - User Sign-In

- A session is opened with correct credentials.
- An error message that does not disclose account information is shown for incorrect credentials.
- A user who is not signed in cannot access protected operations.

### US-03 - Property Listing

- Each card contains a title, price, location, listing type and cover photo.
- Only active listings are shown.
- A clear empty state message is shown when there are no results.

### US-04 - Listing Details

- The selected listing's description, price, location, main features and photos are shown.
- A suitable error state is shown for a listing that cannot be found.
- The appointment request action is accessible from the detail page.

### US-05 - Listing Filters

- The user can select a city and a sale or rental type.
- A minimum and maximum price can be entered.
- Only listings that match all active filters are shown.
- Filters can be cleared to return to the full list.

### US-06 - Listing Management

- An authorized user can create a listing with the required fields.
- The user can edit or delete only their own listing.
- A field-level error message is shown for invalid data.
- Successful operations are reflected in the listing page.

### US-07 - Viewing Appointment

- A signed-in user can choose a future date and time.
- An overlapping active appointment for the same listing is not accepted.
- A new appointment that starts exactly when another one ends does not overlap.
- The status of a successful request is shown to the user.
- Only the real estate agent assigned to that appointment sees the Approve and Reject buttons for a pending request.
- The API verifies the agent role and the assignment to the appointment for both actions. Owning the listing does not grant authority by itself.
- If no agent is assigned, nobody can approve or reject the request. An unauthorized action does not change the status of the request.

### US-08 - Favorites

- A signed-in user can add a listing to favorites and remove it.
- The favorite state is kept when the page is refreshed.
- The user can see their favorites in a single list.

### US-09 - Administrator Listing Moderation

- Only the administrator role can access the moderation screen.
- The administrator can deactivate a listing and record the reason.
- A deactivated listing is not shown in the public list.

### US-10 - Map View

- Listings with location information are marked on the map.
- The listing's basic information is shown when a marker is selected.
- A listing without location information does not cause an error in the application.

## Backlog Maintenance Rule

Gamze Nur Asiltürk reviews the priorities before each Sprint Planning. New requests are not taken directly into development. They are first added to this backlog with a user story, acceptance criteria, an estimate and a priority.
