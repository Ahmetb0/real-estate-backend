# Technology Decision Record

| Field | Value |
| :--- | :--- |
| Decision owner | Development team. Scope approval: 220316043 - Gamze Nur Asiltürk - Product Owner |
| Date | 15.12.2026 |
| Status | .NET + React adopted |

## Context

The project consists of a web interface and a backend service that provides the listing and appointment business rules. Course requirements, team experience, delivery time and testability were considered in the technology decision.

## Decision

- Backend: C# / .NET Web API
- Frontend: React
- API communication: HTTP and JSON
- Source control: Git and GitHub
- Work tracking: Jira or GitHub Projects
- Automated checks: GitHub Actions

## Rationale

- The existing repository contains `.NET` solution and test projects.
- .NET is suitable for layered backend development and automated testing.
- React supports responsive web interface development with reusable components.
- Separate frontend and backend structures match the distribution of roles in the team.

## Implementation Status in Sprint 4

The team continued with C# and ASP.NET Core 9 instead of the alternative considered at the start.
The API accesses SQLite data through EF Core. Backend tests use xUnit.
The frontend is developed with React and TypeScript. Vite handles the build and Vitest runs the tests.

The [backend project file](../../src/RealEstate.Api/RealEstate.Api.csproj) and the
[frontend dependencies](https://github.com/Ahmetb0/real-estate-frontend/blob/ac31d60/package.json)
document this technology choice.

## Conditions for Change

The following records are required for a technology change:

- Instructor approval
- Team decision date and participants
- Impact analysis on existing work
- New delivery plan
- Product Backlog and Definition of Done updates

Unless these conditions are met, the main technology remains `.NET + React`.
