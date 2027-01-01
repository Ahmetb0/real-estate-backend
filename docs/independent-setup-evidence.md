# Independent Setup Verification Evidence

This record was completed by a **team member other than the DevOps author**, who set up and ran `real-estate-backend` on her own computer from a fresh clone, using the commands in `SETUP.md`.

---

## 1. Tester & Environment Information

| Field | Value |
| :--- | :--- |
| **Tester Name & Role** | Nisa Şanverdi, Frontend Developer (`SCRUM-34`) |
| **Date (UTC)** | 2027-01-01, 15:53 - 16:04 |
| **Operating System & Shell** | Microsoft Windows 11 Pro (10.0.22631), Windows PowerShell 5.1.22621.6133 |
| **Git Branch / Commit SHA Tested** | `main` / `1e1c61cf38dda742b4fad43ddec7cb4d082c3d80` (tag `v1.1.0`) |
| **.NET SDK Version (`dotnet --version`)** | `9.0.321` |
| **Docker Version (`docker --version`)** | `Docker version 29.10.2, build 57d3ebd` |
| **Docker Compose Version (`docker compose version`)** | `Docker Compose version v5.8.1` |

---

## 2. Commands Executed (Following `SETUP.md`)

```powershell
git clone https://github.com/Ahmetb0/real-estate-backend.git
cd real-estate-backend
dotnet restore
dotnet build --no-restore
dotnet test --no-build
docker compose up --build -d
docker compose ps
curl.exe -i http://localhost:8080/health
curl.exe -s http://localhost:8080/api/listings
docker compose down -v
docker compose up --build -d
docker compose ps
curl.exe -i http://localhost:8080/health
```

The PowerShell transcript did not capture all native command output. The versions, commit SHA, build and test output in this record come from a second run of those commands in the same clone. The HTTP responses come from screenshots of the first run.

Docker Compose startup:

```text
[+] up 4/4
 ✔ Image real-estate-api:latest               Built                                   39.0s
 ✔ Volume real-estate-backend_realestate_data Created                                  0.0s
 ✔ Network real-estate-backend_default        Created                                  0.0s
 ✔ Container realestate-api                   Started                                  0.5s
```

---

## 3. Smoke Test Verification (`/health` & `/api/listings`)

```text
PS> curl.exe -i http://localhost:8080/health
HTTP/1.1 200 OK
Content-Type: application/json; charset=utf-8
Date: Fri, 01 Jan 2027 15:58:05 GMT
Server: Kestrel
Transfer-Encoding: chunked

{"status":"Healthy","timestampUtc":"2027-01-01T15:58:05.4923209Z","database":{"provider":"SQLite","connected":true}}
```

`GET /api/listings` returned the six synthetic listings. Shortened to id, title, city, type and price:

| id | title | city | listingType | price |
| :---: | :--- | :--- | :--- | ---: |
| 1 | Alsancak Seafront 2BR Apartment | Izmir | Rent | 1850.0 |
| 2 | Karsiyaka Modern 3BR Residence | Izmir | Sale | 240000.0 |
| 3 | Kadikoy Central Studio Loft | Istanbul | Rent | 1450.0 |
| 4 | Besiktas Bosphorus View Penthouse | Istanbul | Sale | 520000.0 |
| 5 | Cankaya Garden Family Townhouse | Ankara | Sale | 310000.0 |
| 6 | Oran Parkside 2BR Flat | Ankara | Rent | 1200.0 |

`dotnet build` and `dotnet test --no-build` (Turkish SDK output: 0 failed, 121 passed, 0 skipped):

```text
Oluşturma başarılı oldu.
    0 Uyarı
    0 Hata

Başarılı!  - Başarısız:     0, Başarılı:   121, Atlanan:     0, Toplam:   121, Süre: 9 s - RealEstate.Tests.dll (net9.0)
```

---

## 4. Synthetic Data Reset Verification

After `docker compose down -v` and `docker compose up --build -d`, the container was `Up 25 seconds (healthy)` and the API answered:

```text
PS> curl.exe -i http://localhost:8080/health
HTTP/1.1 200 OK
Content-Type: application/json; charset=utf-8
Date: Fri, 01 Jan 2027 16:00:32 GMT
Server: Kestrel
Transfer-Encoding: chunked

{"status":"Healthy","timestampUtc":"2027-01-01T16:00:33.1672328Z","database":{"provider":"SQLite","connected":true}}
```

---

## 5. Friction, Issues Encountered & Documentation Improvements

| # | Step in `SETUP.md` | Issue / Confusion Observed | Resolution / Update Made to `SETUP.md` |
| :--- | :--- | :--- | :--- |
| 1 | 1. Prerequisites | `dotnet --version` reported `No .NET SDKs were found`. | Installed the SDK with `winget install Microsoft.DotNet.SDK.9`. Command added to the guide. |
| 2 | 1. Prerequisites | The Docker engine did not respond until the Windows features `VirtualMachinePlatform` and WSL were enabled and WSL was updated. | Enabled both features, restarted and ran `wsl --update --web-download`. Windows note added. |
| 3 | 1. Prerequisites | The WSL update failed with error 1603 because drive C: had only 1.1 GB free. | Freed disk space and retried. 13.6 GB free was enough. Disk space note added. |
| 4 | 4. Running with Docker Compose | `docker compose ps` in a new terminal returned `no configuration file provided: not found`. | Ran it again from the repository root. Section 4 now says where to run the commands. |

---

## 6. Acceptance Scenarios in the Web UI

Run on 2027-01-01, 16:14 - 16:21 UTC, with the backend container from section 4 and `real-estate-frontend` started with `npm run dev`. The application source is identical to frontend tag `v1.1.0`.

| Scenario | Action | Observed result | Status |
| :--- | :--- | :--- | :---: |
| `AT-01` | Filter by city `Izmir` and max price `250000` | Alsancak (Rent) and Karsiyaka (Sale) listed | Pass |
| `AT-02` | Register a new customer | Account created and signed in as Customer | Pass |
| `AT-02` | Book Alsancak for 4 Jan 2027, 10:00 - 11:00 | Appointment created as Pending | Pass |
| `AT-02` | Book the same slot again | `The requested time slot overlaps with an existing appointment.` Total stayed at 1 | Pass |
| `AT-03` | Cancel the appointment | Status changed to Cancelled | Pass |
| `AT-03` | Book the same slot after cancelling | Accepted as Pending. Total 2, Cancelled 1 | Pass |
| Extra check | Sign in with a wrong password | Access denied, but the message is unclear. See the finding below | Finding |

The booking, overlap, cancel and re-book steps were repeated with a second customer on the Karsiyaka listing, with the same results. Late cancellation was not tested in this run.

**Finding:** A wrong password shows `Authentication required. Please sign in and try again.` US-02 expects an error about the credentials that does not reveal account details. The fix is tracked under `SCRUM-37`.

**AT-01: filtered listings**

![Filtered listings](evidence/scrum-34/at-01-filter.png)

**AT-02: overlapping booking rejected**

![Overlapping booking rejected](evidence/scrum-34/at-02-overlap.png)

**AT-03: cancelled slot booked again**

![Cancelled slot booked again](evidence/scrum-34/at-03-cancel-and-rebook.png)

**Finding: unclear sign-in message**

![Unclear sign-in message](evidence/scrum-34/sign-in-error-before-fix.png)

---

## 7. Independent Setup Sign-Off

- [x] Cloned repository fresh and followed the commands in `SETUP.md`.
- [ ] Completed without external help. Guided help from an AI assistant was used, mainly for the Docker and WSL problems in section 5.
- [x] `dotnet build` and `dotnet test` succeeded locally.
- [x] `docker compose up --build -d` started cleanly and container reached `healthy` state.
- [x] `GET /health` returned HTTP `200 OK` with `"status": "Healthy"` and `"connected": true`.
- [x] Any setup friction was logged above and reflected in `SETUP.md`.

**Tester Sign-Off (Name / Date):** Nisa Şanverdi / 2027-01-01
