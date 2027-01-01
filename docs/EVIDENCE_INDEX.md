# PropView software engineering evidence

This review covers backend [b01514e](https://github.com/Ahmetb0/real-estate-backend/commit/b01514e) on main. The [CI run](https://github.com/Ahmetb0/real-estate-backend/actions/runs/52721221411) passed both jobs. The release table lists later tag evidence separately.

## Product and architecture

| Review question | Evidence |
| --- | --- |
| Who built the product and why? | [Overview](../README.md), [team roles](product/TEAM_ROLES.md), [vision](product/PRODUCT_VISION.md), [product evidence](product/PO_EVIDENCE_INDEX.md) |
| What can the customer do? | [Scope](product/MVP_SCOPE.md), [requirements](product/REQUIREMENTS.md), [SRS](product/SRS.md), [backlog](product/PRODUCT_BACKLOG.md) |
| How does booking work? | [Use cases](uml/use-case.png), [normal sequence](uml/sequence-booking-normal.png), [conflict sequence](uml/sequence-booking-conflict.png), [class diagram](uml/class-diagram.png), [state diagram](uml/state-diagram.png) |
| Which tools support delivery? | [Technology decision](product/TECHNOLOGY_DECISION.md), [toolchain](toolchain/toolchain.md), [integration diagram](toolchain/toolchain-integration.png) |
| How does the team review changes? | [Definition of Done](DEFINITION_OF_DONE.md), [PR template](../.github/pull_request_template.md), [review example](https://github.com/Ahmetb0/real-estate-backend/pull/1) |

## Implementation and test evidence

| Scenario | Implementation and verification |
| --- | --- |
| Account registration and login | [PR 14](https://github.com/Ahmetb0/real-estate-backend/pull/14) and [authentication tests](../tests/RealEstate.Tests/AuthApiTests.cs) |
| Property search and agent access | [Property API](../src/RealEstate.Api/Endpoints/PropertyEndpoints.cs) and [authorization tests](../tests/RealEstate.Tests/PropertyAuthorizationTests.cs) |
| Adjacent and overlapping appointments | [Scheduling tests](../tests/RealEstate.Tests/AppointmentConflictTests.cs) allow a viewing at 11:00 after a 10:00–11:00 booking. An overlapping request returns HTTP 409 in the [API tests](../tests/RealEstate.Tests/AppointmentApiTests.cs). |
| Rebooking after cancellation (DEF-03) | [Slot release](https://github.com/Ahmetb0/real-estate-backend/pull/10) and [booking service](../src/RealEstate.Api/Services/BookingService.cs). The API test CreateAppointment_AllowsRebooking_WhenExistingSlotIsCancelled checks reuse of the same slot. |
| Late cancellation | The [configuration](../src/RealEstate.Api/appsettings.json) sets a two-hour threshold. The [policy](../src/RealEstate.Core/Authorization/AppointmentCancellationPolicy.cs) allows immediate cancellation at exactly two hours. Below that threshold, only the assigned active agent can decide a pending request. See [review endpoints](../src/RealEstate.Api/Endpoints/CancellationEndpoints.cs) and [access tests](../tests/RealEstate.Tests/CancellationApiTests.cs). |
| Frontend integration | [Frontend PR 6](https://github.com/Ahmetb0/real-estate-frontend/pull/6) covers the typed client. Its [checks](https://github.com/Ahmetb0/real-estate-frontend/actions/runs/53001509049) passed. The PR was open at review time. |
| Core coverage | [SCRUM-31 report](coverage-evidence.md), [capture](evidence/scrum31_core_coverage.PNG) and [PR 19](https://github.com/Ahmetb0/real-estate-backend/pull/19). This run passed 98 of 98 tests. RealEstate.Core reached 100% line and branch coverage against an 80% target. This figure applies only to Core. |

### Test-driven development and peer review

| ID | Evidence | Interpretation |
| --- | --- | --- |
| EV-01 | [Failed run at 2658a16](https://github.com/Ahmetb0/real-estate-backend/actions/runs/49287351148), [CI screenshot](evidence/tdd_red_ci.PNG), [local result](evidence/tdd_red_dotnet_test_evidence.PNG) | The team added the adjacent appointment tests first. |
| EV-02 | [Passing run at 386baee](https://github.com/Ahmetb0/real-estate-backend/actions/runs/49287951742), [CI screenshot](evidence/tdd_green_ci.PNG), [local result](evidence/tdd_green_dotnet_test_evidence.PNG) | The scheduling implementation passed the tests. |
| EV-03 | [PR 1 commits](https://github.com/Ahmetb0/real-estate-backend/pull/1/commits), [commit history](evidence/pr1_commits.PNG) | The test commit precedes the implementation. |
| EV-04 | [Review](evidence/pr1_batuhan_approved_merged_1.jpeg), [approval](evidence/pr1_batuhan_approved_merged_2.jpeg), [merge](evidence/pr1_batuhan_approved_merged_3.png) | These captures document review of PR 1. |

The earlier [24-hour deadline exercise](tdd-cancellation-deadline.md) has its own [revision record](ci-evidence.md). Compare the [test](https://github.com/Ahmetb0/real-estate-backend/commit/44444f1), [implementation](https://github.com/Ahmetb0/real-estate-backend/commit/af66717) and [refactor](https://github.com/Ahmetb0/real-estate-backend/commit/d74f039). GitHub Actions returned no runs for the two original deadline revisions. The failed and passing runs above belong to the adjacent appointment tests. The live cancellation API uses the separate two-hour policy above.

## Sprint records

| Sprint | Planning | Jira | Board history |
| --- | --- | --- | --- |
| 1 | [Plan](scrum/SPRINT_1_PLANNING.md) | [Sprint 1](evidence/sprint1.PNG) | [Capture 1](evidence/sprint1_board_0.PNG), [Capture 2](evidence/sprint1_board_1.PNG), [Capture 3](evidence/sprint1_board_2.PNG) |
| 2 | [Plan](scrum/SPRINT_2_PLANNING.md) | [Sprint 2](evidence/sprint2.PNG) | [Capture 1](evidence/sprint2_board_0.PNG), [Capture 2](evidence/sprint2_board_1.PNG), [Capture 3](evidence/sprint2_board_2.PNG) |
| 3 | [Plan](scrum/SPRINT_3_PLANNING.md) | [Sprint 3](evidence/sprint3.PNG) | [Capture 1](evidence/sprint3_board_0.PNG), [Capture 2](evidence/sprint3_board_1.PNG), [Capture 3](evidence/sprint3_board_2.PNG) |
| 4 | [Plan](scrum/SPRINT_4_PLANNING.md) | [Sprint 4](evidence/sprint4.PNG) | [Capture 1](evidence/sprint4_board_0.PNG), [Capture 2](evidence/sprint4_board_1.PNG), [Capture 3](evidence/sprint4_board_2.PNG) |

[Daily Scrum](scrum/DAILY_SCRUM_LOG.md), [defect log](scrum/DEFECT_LOG.md) and [retrospectives](scrum/RETROSPECTIVE_LOG.md) track progress and corrective action.

## Build, packaging and release history

The [workflow](../.github/workflows/ci.yml) ran [Build & Test](https://github.com/Ahmetb0/real-estate-backend/actions/runs/52721221411/job/163167230736) and [Package & Container Smoke Test](https://github.com/Ahmetb0/real-estate-backend/actions/runs/52721221411/job/163167624775). See the [Dockerfile](../Dockerfile), [Compose configuration](../docker-compose.yml), [health tests](../tests/RealEstate.Tests/HealthEndpointTests.cs) and [CORS tests](../tests/RealEstate.Tests/CorsTests.cs).

| Backend tag | Commit | GitHub Actions |
| --- | --- | --- |
| [v0.1.0](https://github.com/Ahmetb0/real-estate-backend/tree/v0.1.0) | [7ca7eab](https://github.com/Ahmetb0/real-estate-backend/commit/7ca7eab) | [Passed](https://github.com/Ahmetb0/real-estate-backend/actions/runs/51412271106) |
| [v0.1.1](https://github.com/Ahmetb0/real-estate-backend/tree/v0.1.1) | [b56cdc9](https://github.com/Ahmetb0/real-estate-backend/commit/b56cdc9) | [Passed](https://github.com/Ahmetb0/real-estate-backend/actions/runs/52513298195) |
| [v0.2.0](https://github.com/Ahmetb0/real-estate-backend/tree/v0.2.0) | [b01514e](https://github.com/Ahmetb0/real-estate-backend/commit/b01514e) | [Passed](https://github.com/Ahmetb0/real-estate-backend/actions/runs/52721669781) |
| [v0.3.0](https://github.com/Ahmetb0/real-estate-backend/tree/v0.3.0) | [dd51a95](https://github.com/Ahmetb0/real-estate-backend/commit/dd51a95) | [Passed](https://github.com/Ahmetb0/real-estate-backend/actions/runs/53001552000) |
| [v1.0.0](https://github.com/Ahmetb0/real-estate-backend/tree/v1.0.0) | [e9d9550](https://github.com/Ahmetb0/real-estate-backend/commit/e9d9550) | Release baseline (PR #24) |
| [v1.0.1](https://github.com/Ahmetb0/real-estate-backend/tree/v1.0.1) | [2f65730](https://github.com/Ahmetb0/real-estate-backend/commit/2f65730) | CORS & RBAC patch (PR #25) |
| [v1.1.0](https://github.com/Ahmetb0/real-estate-backend/tree/v1.1.0) | [1e1c61c](https://github.com/Ahmetb0/real-estate-backend/commit/1e1c61c) | Admin/Agent property creation (PR #26) |

### Release and verification evidence

- **Independent setup (completed 2027-01-01).** Both the [independent verification record](independent-setup-evidence.md) (Nisa Şanverdi, backend `v1.1.0`) and the [clean-slate acceptance record](independent_setup_acceptance_evidence_scrum_34.md) (`AT-01`–`AT-03`) are complete.
- **Rollback (completed 2027-01-01).** The [rollback drill record](rollback_drill_evidence_scrum_33.md) documents the `v1.1.0-broken` → `v1.0.0` recovery, `/health` HTTP 200 verification, and SQLite persistence check.
- **Acceptance and publication (updated 2027-01-01).** Product Owner acceptance decisions (`Accepted` for Sprint 1–4 and `Conditionally accepted` for Post-S4) are recorded in [PRODUCT_ACCEPTANCE_LOG.md](product/PRODUCT_ACCEPTANCE_LOG.md), and releases `v1.0.0`, `v1.0.1`, and `v1.1.0` are tagged.

## Final presentation guide

Start with a property search and a signed-in booking. Use the two sequence diagrams to compare an adjacent request with an overlapping one. Show how cancellation releases the slot, then explain who can review a late request. Close with the Core coverage report and the release checks still awaiting evidence.
