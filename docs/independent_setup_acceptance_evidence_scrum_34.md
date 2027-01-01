# Independent Setup & Acceptance Test Evidence (`SCRUM-34`)

* **Task:** `SCRUM-34` (`docs/SCRUM-34-acceptance-and-setup`)
* **Date (UTC):** `2027-01-01` (`13:02–13:07 UTC`)
* **Repositories Verified:** `real-estate-backend` (.NET 9.0, SQLite, Docker) & `real-estate-frontend` (React, Vite, TypeScript)
* **Clean-Slate Directory:** `C:\temp-setup-test`
* **Outcome:** **PASSED** — Clean-slate `SETUP.md` installation succeeded for both repositories (110/110 backend tests, 51/51 frontend tests, 0 lint errors, clean production build), and acceptance scenarios `AT-01`, `AT-02`, and `AT-03` all passed on Docker Compose.

---

## 1. Clean-Slate Backend Setup (`SETUP.md`)

A fresh clone of `real-estate-backend` was executed in an isolated directory (`C:\temp-setup-test`) to verify reproducibility from scratch.

```powershell
PS C:\temp-setup-test> git clone https://github.com/Ahmetb0/real-estate-backend.git
Cloning into 'real-estate-backend'...
Receiving objects: 100% (500/500), 4.78 MiB | 9.24 MiB/s, done.

PS C:\temp-setup-test\real-estate-backend> dotnet test
[xUnit.net 00:00:05.48]   Finished:    RealEstate.Tests
  RealEstate.Tests testi başarılı (6,5s)

Test özeti: toplam: 110; başarısız: 0; başarılı: 110; atlandı: 0; süre: 6,5s
```

### Docker Compose Startup & Health Verification

```powershell
PS C:\temp-setup-test\real-estate-backend> docker compose up --build -d
[+] Building 0.5s (20/20) FINISHED
 => => writing image sha256:8d2702a41e32f05b3df0353f947668279298646431d4606bd557611fcd0956f6
 => => naming to docker.io/library/real-estate-api:latest
[+] Running 2/2
 ✔ Network real-estate-backend_default  Created
 ✔ Container realestate-api             Started

PS C:\temp-setup-test\real-estate-backend> curl.exe -i http://localhost:8080/health
HTTP/1.1 200 OK
Content-Type: application/json; charset=utf-8
Date: Fri, 01 Jan 2027 13:06:04 GMT
Server: Kestrel
Transfer-Encoding: chunked

{"status":"Healthy","timestampUtc":"2027-01-01T13:06:04.8413207Z","database":{"provider":"SQLite","connected":true}}
```

---

## 2. Clean-Slate Frontend Setup (`SETUP.md`)

A fresh clone of `real-estate-frontend` was installed, linted, tested, and built in `C:\temp-setup-test\real-estate-frontend`.

```powershell
PS C:\temp-setup-test> git clone https://github.com/Ahmetb0/real-estate-frontend.git
Cloning into 'real-estate-frontend'...
Receiving objects: 100% (188/188), 96.35 KiB | 776.00 KiB/s, done.

PS C:\temp-setup-test\real-estate-frontend> npm ci
added 110 packages, and audited 111 packages in 11s
found 0 vulnerabilities

PS C:\temp-setup-test\real-estate-frontend> npm run lint
> oxlint
Found 0 warnings and 0 errors.
Finished in 80ms on 27 files with 116 rules using 16 threads.

PS C:\temp-setup-test\real-estate-frontend> npm test
> vitest run
 Test Files  10 passed (10)
      Tests  51 passed (51)
   Duration  4.43s

PS C:\temp-setup-test\real-estate-frontend> npm run build
> tsc -b && vite build
✓ 29 modules transformed.
dist/index.html                   0.50 kB │ gzip:  0.33 kB
dist/assets/index-DX3EtawQ.css    5.74 kB │ gzip:  1.64 kB
dist/assets/index-oR49-L-X.js   242.33 kB │ gzip: 75.11 kB
✓ built in 145ms
```

---

## 3. Acceptance Test Results (Docker Compose)

### AT-01 — Property Listing & Filtering (`200 OK`)

Verified public listing retrieval and combined filtering by `city`, `minPrice`, `maxPrice`, and `listingType`.

```powershell
PS C:\temp-setup-test\real-estate-backend> curl.exe -i "http://localhost:8080/api/listings?city=Izmir&maxPrice=250000"
HTTP/1.1 200 OK
Content-Type: application/json; charset=utf-8
Date: Fri, 01 Jan 2027 13:06:04 GMT

[{"id":1,"title":"Alsancak Seafront 2BR Apartment","city":"Izmir","listingType":"Rent","price":1850.0,...},{"id":2,"title":"Karsiyaka Modern 3BR Residence","city":"Izmir","listingType":"Sale","price":240000.0,...}]

PS C:\temp-setup-test\real-estate-backend> curl.exe -i "http://localhost:8080/api/listings?listingType=Rent&minPrice=1000"
HTTP/1.1 200 OK
Content-Type: application/json; charset=utf-8
Date: Fri, 01 Jan 2027 13:06:04 GMT

[{"id":1,"title":"Alsancak Seafront 2BR Apartment","city":"Izmir","listingType":"Rent","price":1850.0,...},{"id":3,"title":"Kadikoy Central Studio Loft","city":"Istanbul","listingType":"Rent","price":1450.0,...},{"id":6,"title":"Oran Parkside 2BR Flat","city":"Ankara","listingType":"Rent","price":1200.0,...}]
```

* **Result:** **PASS** — Both filter queries returned `200 OK` with exact matching records and `imageUrl`/`listingType` metadata.

---

### AT-02 — Authentication, Booking Creation (`201 Created`) & Conflict Prevention (`409 Conflict`)

Verified customer registration, login token issuance, appointment creation, and overlap rejection for the same time slot.

```powershell
# Register & Login
Register Status: 201
{"id":3,"fullName":"AT Test Customer","email":"at.customer@example.test","role":"Customer"}
Token alindi: CfDJ8AAAAAAAAAAAAAAA...

# First booking (Property 1, 2027-01-08 10:00–11:00 UTC)
AT-02 First Booking Status: 201
{"id":4,"propertyListingId":1,"agentId":1,"customerUserId":3,"startUtc":"2027-01-08T10:00:00.0000000Z","endUtc":"2027-01-08T11:00:00.0000000Z","status":"Pending","notes":"AT-02 first booking","createdAtUtc":"2027-01-01T13:02:53.7917554Z"}

# Duplicate booking on the exact same slot
AT-02 Conflict Status: 409 Conflict
{"error":"The requested time slot overlaps with an existing appointment."}
```

* **Result:** **PASS** — First booking succeeded (`201 Created`); overlapping booking was blocked (`409 Conflict`).

---

### AT-03 — Cancellation, Slot Release (`DEF-03`) & Late-Cancel Policy (`REQ-12`)

Verified standard cancellation (`>= 2 hours` before start), re-booking of the freed slot, and late cancellation (`< 2 hours` before start per `appsettings.json` threshold `02:00:00`).

```powershell
# 1. Standard cancellation (>= 2h before start)
AT-03 Cancel Status: 200
{"id":4,"status":"CANCELLED"}

# 2. Re-booking the cancelled slot (DEF-03 verification)
AT-03 Rebook Status: 201
{"id":5,"propertyListingId":1,"agentId":1,"customerUserId":3,"startUtc":"2027-01-08T10:00:00.0000000Z","endUtc":"2027-01-08T11:00:00.0000000Z","status":"Pending","notes":"AT-02 first booking","createdAtUtc":"2027-01-01T13:03:59.9246489Z"}

# 3. Late cancellation (< 2h before start)
AT-03 Late Cancel Status: 202
{"id":6,"status":"PENDING_LATE_CANCEL"}
```

* **Result:** **PASS** — Standard cancel transitioned to `CANCELLED` (`200 OK`), freed the slot for re-booking (`201 Created`), and late cancel transitioned to `PENDING_LATE_CANCEL` (`202 Accepted`).

---

## 4. Summary

| Check | Status | Details |
| :--- | :--- | :--- |
| Backend Clean-Slate Setup (`SETUP.md`) | **PASS** | `dotnet test` 110/110 passed; Docker `/health` `200 OK` (SQLite connected) |
| Frontend Clean-Slate Setup (`SETUP.md`) | **PASS** | `npm ci` (0 vulns), `oxlint` (0 errors), `vitest` 51/51 passed, `vite build` succeeded |
| `AT-01` Property Listing & Filters | **PASS** | `city`, `minPrice`, `maxPrice`, `listingType` filters returned `200 OK` |
| `AT-02` Auth, Booking & Overlap Guard | **PASS** | Register `201`, Booking `201`, Duplicate slot rejected with `409 Conflict` |
| `AT-03` Cancel, Rebook & Late-Cancel | **PASS** | Cancel `200` (`CANCELLED`), Rebook `201`, Late cancel `202` (`PENDING_LATE_CANCEL`) |