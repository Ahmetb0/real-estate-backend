# Definition of Done (DoD) — Real Estate Appointment System

A Product Backlog Item (User Story / Task) is considered **Done** only when all the following criteria are met:

1. **Code & Standards:** Code is implemented on a feature branch (`feature/<jira-id>-short-desc`), adheres to team formatting/linting rules (`dotnet format` / `Oxlint`), and contains no hardcoded secrets or credentials.
2. **Automated Tests & TDD:** Unit tests are written and passing. If the task involves a business rule, at least one documented **Red–Green–Refactor** TDD cycle is committed and linked.
3. **Code Review (PR):** A Pull Request is opened, reviewed, and approved by at least **one other team member** (excluding the author) with actionable review comments resolved.
4. **CI Pipeline Green:** All automated build, lint, and test stages pass on the CI pipeline (GitHub Actions) before merging into `main`.
5. **Traceability & Documentation:** The commit/PR references the corresponding Jira issue ID and Requirement ID (e.g., `REQ-05`), and relevant UML diagrams or API docs are updated if affected.
6. **Acceptance Verification:** Acceptance criteria defined in the Jira ticket are verified against the running application (local Docker Compose or staging environment).
