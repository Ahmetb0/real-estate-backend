# Rollback & Recovery Rehearsal Guide and Evidence Template

This document defines the reproducible rollback procedure for `real-estate-backend` using versioned Docker image tags while preserving the persistent `realestate_data` SQLite volume, explains SQLite data compatibility constraints during rollback, and provides evidence capture blocks for an actual rollback rehearsal.

---

## 1. Rehearsal Metadata

| Field | Value |
| :--- | :--- |
| **Rehearsal Date (UTC)** | `[PASTE REAL OUTPUT HERE]` |
| **Operator Name / Role** | `[PASTE REAL OUTPUT HERE]` |
| **Host OS & Docker Version** | `[PASTE REAL OUTPUT HERE]` |
| **Known-Good Release Tag / Commit SHA** | `v0.1.0` — `[PASTE REAL OUTPUT HERE]` |
| **Simulated Bad Release Tag / Commit SHA** | `v0.2.0-rc1` — `[PASTE REAL OUTPUT HERE]` |
| **CI Run URL (Tag Build)** | `[PASTE REAL OUTPUT HERE]` |

---

## 2. Step-by-Step Rollback Rehearsal Procedure

### Step 1 — Build and Run the Known-Good Baseline (`v0.1.0`)

Check out the known-good tag, build a version-tagged Docker image, and start the service using `docker-compose.yml` (which mounts `realestate_data:/app/data`):

```bash
git checkout v0.1.0
docker build -t real-estate-api:v0.1.0 .
API_IMAGE_TAG=v0.1.0 docker compose up -d --no-build
```

Verify the baseline `/health` and seeded synthetic listings:

```bash
curl -i http://localhost:8080/health
curl -s http://localhost:8080/api/properties
```

**Recorded Baseline Output:**

```text
[PASTE REAL OUTPUT HERE]
```

### Step 2 — Back Up the SQLite Database Before Upgrading

Before deploying a newer release, pause writes (stop the API container) and copy `/app/data/realestate.db` from the named volume to a timestamped backup file:

```bash
docker compose stop api
mkdir -p backups
docker run --rm \
  -v real-estate-backend_realestate_data:/data \
  -v "$(pwd)/backups:/backups" \
  alpine sh -c 'cp /data/realestate.db "/backups/realestate-pre-upgrade-$(date -u +%Y%m%dT%H%M%SZ).db"'
docker compose start api
```

*(Note: Verify the exact Docker volume name with `docker volume ls | grep realestate_data` before running the backup command.)*

**Recorded Pre-Upgrade Backup Output:**

```text
[PASTE REAL OUTPUT HERE]
```

### Step 3 — Deploy a Faulty Candidate Release (`v0.2.0-rc1`)

Build or pull the candidate image tagged `real-estate-api:v0.2.0-rc1` (for a rehearsal, this may be a temporary branch/tag with a simulated startup/health failure) and deploy it against the same `realestate_data` volume:

```bash
# Example rehearsal deployment of candidate image
docker build -t real-estate-api:v0.2.0-rc1 .
API_IMAGE_TAG=v0.2.0-rc1 docker compose up -d --no-build
```

Observe the failure via container status, logs, or `/health`:

```bash
docker compose ps
docker compose logs --tail=30 api
curl -i http://localhost:8080/health
```

**Recorded Failure Detection Output:**

```text
[PASTE REAL OUTPUT HERE]
```

### Step 4 — Execute Rollback to `v0.1.0` (Preserving `realestate_data`)

Switch `docker-compose.yml` back to the verified `v0.1.0` image tag **without** passing `-v` (so the `realestate_data` SQLite volume is preserved):

```bash
# Linux / macOS / Git Bash
API_IMAGE_TAG=v0.1.0 docker compose up -d --no-build
```

```powershell
# Windows PowerShell
$env:API_IMAGE_TAG="v0.1.0"; docker compose up -d --no-build
```

Verify the running image tag, container health, and preserved data:

```bash
docker inspect --format='{{.Config.Image}}' realestate-api
docker compose ps
curl -i http://localhost:8080/health
curl -s http://localhost:8080/api/properties
```

**Recorded Post-Rollback Verification Output:**

```text
[PASTE REAL OUTPUT HERE]
```

---

## 3. SQLite Data Compatibility During Rollback

Swapping a Docker image tag rolls back **application binaries only**—it does **not** automatically reverse database schema changes or data mutations already written to `/app/data/realestate.db`.

1. **Additive / Backward-Compatible Changes (Safe Image-Only Rollback):**
   - Adding new tables or nullable columns generally allows the older `v0.1.0` image to continue reading existing tables in `realestate_data` safely without modifying the database file.
2. **Breaking Schema Changes (Requires Backup Restore or Clean Reset):**
   - Renaming or dropping columns/tables, changing column data types, or tightening constraints can cause the older application image to fail queries against the newer schema.
   - Because `DatabaseInitializer` uses EF Core `EnsureCreatedAsync` (and SQLite does not downgrade schema automatically), rolling back past a breaking schema change requires restoring the pre-upgrade `.db` backup taken in Step 2:
     ```bash
     docker compose stop api
     docker run --rm \
       -v real-estate-backend_realestate_data:/data \
       -v "$(pwd)/backups:/backups" \
       alpine sh -c 'rm -f /data/realestate.db-wal /data/realestate.db-shm && cp /backups/<BACKUP_FILENAME>.db /data/realestate.db && chown 1654:1654 /data/realestate.db'
     API_IMAGE_TAG=v0.1.0 docker compose up -d --no-build
     ```
   - Notice that WAL/SHM sidecar files (`*.db-wal`, `*.db-shm`) must be removed when restoring a cold `.db` backup so SQLite does not replay stale journal frames from the broken release, and file ownership must match the container's non-root `app` user (`UID/GID 1654`).
3. **Non-Production / Synthetic Environments:**
   - If only synthetic seed data is needed, a clean volume reset (`docker compose down -v && API_IMAGE_TAG=v0.1.0 docker compose up -d --no-build`) recreates and re-seeds `/app/data/realestate.db` cleanly.

---

## 4. Rehearsal Sign-Off Checklist

- [ ] Known-good image (`real-estate-api:v0.1.0`) built from tagged commit and verified healthy.
- [ ] Pre-upgrade SQLite backup captured from `realestate_data` volume.
- [ ] Faulty candidate (`real-estate-api:v0.2.0-rc1`) failure confirmed via `/health` or container logs.
- [ ] Rollback to `real-estate-api:v0.1.0` restored HTTP `200 OK` (`"status":"Healthy"`) while preserving `realestate_data`.
- [ ] Real command outputs, image tags, and commit SHAs pasted above without fabrication.
