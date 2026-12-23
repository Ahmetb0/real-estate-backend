# Independent Setup Verification Evidence Template

This template is completed by a **team member other than the DevOps author** who sets up and runs `real-estate-backend` from scratch by following `SETUP.md` alone, without verbal walkthroughs or prior local configuration.

---

## 1. Tester & Environment Information

| Field | Value |
| :--- | :--- |
| **Tester Name & Role** | `[PASTE REAL OUTPUT HERE]` |
| **Date (UTC)** | `[PASTE REAL OUTPUT HERE]` |
| **Operating System & Shell** | `[PASTE REAL OUTPUT HERE]` |
| **Git Branch / Commit SHA Tested** | `[PASTE REAL OUTPUT HERE]` |
| **.NET SDK Version (`dotnet --version`)** | `[PASTE REAL OUTPUT HERE]` |
| **Docker Version (`docker --version`)** | `[PASTE REAL OUTPUT HERE]` |
| **Docker Compose Version (`docker compose version`)** | `[PASTE REAL OUTPUT HERE]` |

---

## 2. Commands Executed (Following `SETUP.md`)

List the exact commands run during the independent setup attempt (local SDK run/tests and/or Docker Compose run):

```text
[PASTE REAL OUTPUT HERE]
```

---

## 3. Smoke Test Verification (`/health` & `/api/properties`)

Paste the real terminal output of `curl -i http://localhost:8080/health` (or `http://localhost:5150/health` for local run) and `curl -s http://localhost:8080/api/properties`:

```text
[PASTE REAL OUTPUT HERE]
```

Paste the real terminal output of `dotnet test`:

```text
[PASTE REAL OUTPUT HERE]
```

---

## 4. Synthetic Data Reset Verification (Optional / Recommended)

Paste the real output of resetting the SQLite database (`./scripts/reset-db.sh` / `.\scripts\reset-db.ps1` or `docker compose down -v && docker compose up --build -d`) and confirming `/health` returns `200 OK` afterwards:

```text
[PASTE REAL OUTPUT HERE]
```

---

## 5. Friction, Issues Encountered & Documentation Improvements

| # | Step in `SETUP.md` | Issue / Confusion Observed | Resolution / Update Made to `SETUP.md` | Commit / PR Link |
| :--- | :--- | :--- | :--- | :--- |
| 1 | `[PASTE REAL OUTPUT HERE]` | `[PASTE REAL OUTPUT HERE]` | `[PASTE REAL OUTPUT HERE]` | `[PASTE REAL OUTPUT HERE]` |

---

## 6. Independent Setup Sign-Off

- [ ] Cloned repository fresh and followed `SETUP.md` without external help.
- [ ] `dotnet build` and `dotnet test` succeeded locally.
- [ ] `docker compose up --build -d` started cleanly and container reached `healthy` state.
- [ ] `GET /health` returned HTTP `200 OK` with `"status": "Healthy"` and `"connected": true`.
- [ ] Any setup friction was logged above and reflected in `SETUP.md` (if applicable).

**Tester Sign-Off (Name / GitHub Handle / Date):** `[PASTE REAL OUTPUT HERE]`
