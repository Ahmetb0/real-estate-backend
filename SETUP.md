# Setup, Operations & Recovery Guide

This guide explains how to set up, run, test, reset, and roll back the `real-estate-backend` (.NET 9.0 + SQLite) service from scratch.

## 1. Prerequisites

- **Git** (2.x+)
- **.NET 9.0 SDK** (`dotnet --version` should report `9.0.x`)
- **Docker** and **Docker Compose** (v2+, required for containerized runs)
- **curl** (for smoke testing `/health` and `/api/listings`)

**Windows notes**

- Install the SDK with `winget install Microsoft.DotNet.SDK.9`, then open a new terminal.
- Docker Desktop needs the `VirtualMachinePlatform` and `Microsoft-Windows-Subsystem-Linux` Windows features. Enable them in an administrator PowerShell with `Enable-WindowsOptionalFeature -Online -FeatureName <name> -All -NoRestart`, restart, then run `wsl --update --web-download`.
- Keep enough free space on drive C:. The WSL update alone needed about 1.5 GB. The full setup was verified with 13.6 GB free.
- Start Docker Desktop and wait for **Engine running** before using `docker compose`.

## 2. Configuration & Safe Logging

Default non-sensitive configuration lives in `src/RealEstate.Api/appsettings.json`, and an annotated reference template is provided in `src/RealEstate.Api/appsettings.Example.json`.

- **Local override (optional):** Copy `src/RealEstate.Api/appsettings.Example.json` to `src/RealEstate.Api/appsettings.Development.json` (ignored by `.gitignore`) if you want custom local settings.
- **Environment variable override:** You can override the SQLite path without modifying files:
  ```bash
  export ConnectionStrings__DefaultConnection="Data Source=data/realestate.db"
  ```
- **Security & Logging Policy:**
  - Never commit credentials, secrets, `.env` files, `appsettings.Development.json`, or SQLite database files (`*.db`, `*.db-shm`, `*.db-wal`, `data/`).
  - EF Core sensitive data logging is disabled and log levels default to `Information` (`Warning` for ASP.NET Core and EF Core SQL commands) so sensitive values are not written to logs.

## 3. Running Locally (.NET SDK)

From the repository root:

```bash
# Restore dependencies
dotnet restore

# Build the entire solution
dotnet build --no-restore

# Run all unit and integration tests
dotnet test --no-build

# Start the API locally (defaults to http://localhost:5150)
dotnet run --project src/RealEstate.Api
```

On first startup, the API automatically creates `data/realestate.db` (if missing), initializes the SQLite schema, and inserts repeatable synthetic seed data (fake agents, sample property listings, and sample viewing appointments).

## 4. Running with Docker Compose

From the repository root, build and start the containerized API with persistent SQLite storage via the `realestate_data` named volume:

```bash
docker compose up --build -d
```

Useful container management commands:

```bash
# Check container status and Docker healthcheck state
docker compose ps

# Follow API logs
docker compose logs -f api

# Stop containers while preserving the SQLite volume
docker compose down
```

The API listens on `http://localhost:8080`.

## 5. Smoke Testing (`/health` & Seed Data)

Verify the service is running and connected to SQLite:

```bash
# Docker Compose (port 8080)
curl -i http://localhost:8080/health

# Local dotnet run (default HTTP profile on port 5150)
curl -i http://localhost:5150/health
```

Expected HTTP `200 OK` JSON response:

```json
{
  "status": "Healthy",
  "timestampUtc": "2026-12-23T18:30:00.0000000Z",
  "database": {
    "provider": "SQLite",
    "connected": true
  }
}
```

You can also confirm that synthetic seed data is available:

```bash
curl -s http://localhost:8080/api/listings
```

## 6. Synthetic Data Reset Procedure

All seeded records are synthetic placeholders (using `@example.test` addresses and sample property names). To wipe the database and regenerate a clean seeded state:

### Option A: Local SQLite Reset

Stop the running API process (`Ctrl+C`), remove the SQLite files, and restart:

```bash
# Linux / macOS / Git Bash
./scripts/reset-db.sh
dotnet run --project src/RealEstate.Api
```

```powershell
# Windows PowerShell
.\scripts\reset-db.ps1
dotnet run --project src/RealEstate.Api
```

Or run the raw command directly:

```bash
rm -f data/realestate.db data/realestate.db-shm data/realestate.db-wal
dotnet run --project src/RealEstate.Api
```

### Option B: Docker Compose Reset (Named Volume)

```bash
# Stops the container, deletes the realestate_data volume, rebuilds, and re-seeds
docker compose down -v
docker compose up --build -d
```

Or use the helper script:

```bash
./scripts/reset-db.sh --docker        # Linux / macOS / Git Bash
.\scripts\reset-db.ps1 -Docker        # Windows PowerShell
```

## 7. CI Pipeline Release Gate

GitHub Actions (`.github/workflows/ci.yml`) runs on every `push` and `pull_request` to `main`:

1. **`build-and-test`**: Restores, builds in `Release` mode, executes `dotnet test` with `XPlat Code Coverage` and TRX reporting, and uploads `TestResults` artifacts with `if: always()`.
2. **`package`** (`needs: build-and-test`): Validates `docker-compose.yml`, builds the Docker image tagged with the commit SHA, starts a container, and verifies `GET /health` returns HTTP 200 with `"status":"Healthy"`. Any build or test failure blocks this job from running.

## 8. Rollback & Data Compatibility

### Rolling Back Code or Container Image

1. **Identify the last known good release tag or commit:**
   ```bash
   git tag --sort=-creatordate
   ```
2. **Stop the currently running service** before restoring or switching versions so no writes occur during rollback:
   ```bash
   docker compose down
   ```
3. **Check out the previous release tag** (or redeploy the previously tagged Docker image, e.g., `real-estate-api:<previous-sha-or-tag>`):
   ```bash
   git checkout <previous-tag>
   docker compose up --build -d
   ```
4. **Verify health after rollback:**
   ```bash
   curl -f http://localhost:8080/health
   ```

### SQLite Backup & Schema Compatibility Guidelines

- **Back up before upgrades:** Before deploying a release that changes the database schema, stop writes (or stop the container) and copy the SQLite database file from the volume:
  ```bash
  docker compose stop api
  docker run --rm -v real-estate-backend_realestate_data:/data -v "$(pwd)/backups:/backups" alpine \
    cp /data/realestate.db "/backups/realestate-$(date -u +%Y%m%dT%H%M%SZ).db"
  docker compose start api
  ```
- **Prefer backward-compatible (additive) schema changes:** Adding nullable columns or new tables allows an older application release to continue reading existing tables safely if a rollback is needed.
- **Handling breaking schema changes on rollback:** Because SQLite `EnsureCreated` does not downgrade an altered schema, rolling back past a breaking schema change requires restoring the pre-upgrade `.db` backup file (or resetting the volume with `docker compose down -v` in non-production/synthetic environments) before starting the older image.

## 9. Access Control, Demo Accounts & Cancellation Rules

Use the token from `POST /api/auth/login` as `Authorization: Bearer <token>`.
Sessions expire after one hour or on API restart. Public registration (`POST /api/auth/register`) always assigns the `Customer` role.

Default demo accounts seeded idempotently on startup:
- **Admin:** `admin@gmail.com` / `12345678` (full property and appointment management)
- **Agent:** `alex.agent@example.test` / `12345678` (linked to Agent 1; manages own properties and assigned appointments)
- **Customer:** Register a new account via `POST /api/auth/register` (synthetic placeholder `jordan.customer@example.test` is non-login test seed data)

Key endpoint rules:
- Visitors can read active listings at `GET /api/listings` with `city`, `minPrice`, `maxPrice`, and `listingType` (`Sale`/`Rent`) filters.
- All operations under `/api/properties` require an authenticated `Agent` or `Admin` session. `Agent` callers are scoped to their own listings (`403 Forbidden` on another agent's listings); `Admin` can manage all listings.
- `GET /api/appointments` requires authentication and is role-scoped (`Customer`: own bookings, `Agent`: assigned bookings, `Admin`: all bookings).
- `POST /api/appointments` requires authentication, rejects past start times (`400 Bad Request`), rejects inactive listings (`409 Conflict`), and serializes overlap checks via `BookingConcurrencyGate` (`409 Conflict` on overlaps).
- `POST /api/appointments/{id}/confirm` and `/complete` require an assigned `Agent` or `Admin` (`403 Forbidden` for `Customer` or unassigned `Agent`).
- The booking `Customer`, assigned active `Agent`, or `Admin` can call `POST /api/appointments/{id}/cancel`.
  At least two hours before the start this returns `200 OK` and `CANCELLED` (releasing the slot for rebooking).
  Inside two hours it returns `202 Accepted` and `PENDING_LATE_CANCEL` (the slot stays reserved).
  A missing reviewer, a started appointment, or an invalid transition returns `409 Conflict`.
- The assigned `Agent` or `Admin` reads `GET /api/appointments/late-cancellations` and sends
  `POST /api/appointments/late-cancellations/{id}/approve` or
  `POST /api/appointments/late-cancellations/{id}/reject`. Approval cancels the
  appointment; rejection restores `PENDING` or `CONFIRMED`.

Run `dotnet test RealEstate.sln --collect:"XPlat Code Coverage"` to exercise
the full suite with isolated SQLite databases and test-only credentials.
