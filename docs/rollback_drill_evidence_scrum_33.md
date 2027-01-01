# Rollback Drill & Zero-Defect Verification Evidence (`SCRUM-33`)

- **Task:** `SCRUM-33` (`chore/SCRUM-33-rollback-and-fixes`)
- **Date (UTC):** `2027-01-01` (`12:41–12:44 UTC`)
- **Repository:** `real-estate-backend` (.NET 9.0, EF Core SQLite, Docker)
- **Rollback Path:** `real-estate-api:v1.1.0-broken` → `real-estate-api:v1.0.0`
- **Persistent Volume:** `real-estate-backend_realestate_data` (`/app/data`)
- **Outcome:** **PASSED** — Service recovered with zero data loss; all 110 automated tests pass with 0 open defects.

---

## 1. Pre-Release Defect & Test Verification

Before executing the rollback drill, the full unit and integration test suite (including `SCRUM-31` boundary coverage, `SCRUM-32` 5-request concurrency stress tests, and `DEF-03` cancelled-slot rebooking) was executed on `main`:

```powershell
PS C:\Users\Asus\Desktop\real-estate-backend> dotnet test --verbosity normal
...
[xUnit.net 00:00:04.96]   Finished:    RealEstate.Tests
  RealEstate.Tests testi başarılı (5,8s)

Test özeti: toplam: 110; başarısız: 0; başarılı: 110; atlandı: 0; süre: 5,8s
"8,1" sn'de başarılı oluşturun
```

- **Total Tests:** `110`
- **Passed:** `110`
- **Failed:** `0`
- **Open Defects:** `0`

---

## 2. Baseline Verification (`real-estate-api:v1.0.0`)

The stable `v1.0.0` Docker image (`sha256:869316e224c83b72f5e847c413a6244273a814fa2ec6a7995fe4f9ced1e08582`) was built and started with the persistent SQLite named volume attached.

### Container Startup
```powershell
PS C:\Users\Asus\Desktop\real-estate-backend> docker compose down
[+] Running 2/2
 ✔ Container realestate-api             Removed                                              0.3s
 ✔ Network real-estate-backend_default  Removed                                              0.1s

PS C:\Users\Asus\Desktop\real-estate-backend> docker run -d --name realestate-rollback-test -p 8080:8080 -v real-estate-backend_realestate_data:/app/data real-estate-api:v1.0.0
535b49f6ed2ee0d7e7520bfff8dca106e460c74a92acffaab116169787eace00
```

### Health & SQLite Data Check (Baseline)
```powershell
PS C:\Users\Asus\Desktop\real-estate-backend> curl.exe -i http://localhost:8080/health
HTTP/1.1 200 OK
Content-Type: application/json; charset=utf-8
Date: Fri, 01 Jan 2027 12:42:31 GMT
Server: Kestrel
Transfer-Encoding: chunked

{"status":"Healthy","timestampUtc":"2027-01-01T12:42:32.4800193Z","database":{"provider":"SQLite","connected":true}}
```

```powershell
PS C:\Users\Asus\Desktop\real-estate-backend> curl.exe -s http://localhost:8080/api/listings
[{"id":1,"title":"Alsancak Seafront 2BR Apartment",...},{"id":2,"title":"Karsiyaka Modern 3BR Residence",...},{"id":3,"title":"Kadikoy Central Studio Loft",...},{"id":4,"title":"Besiktas Bosphorus View Penthouse",...},{"id":5,"title":"Cankaya Garden Family Townhouse",...},{"id":6,"title":"Oran Parkside 2BR Flat",...}]
```

---

## 3. Faulty Release Deployment (`real-estate-api:v1.1.0-broken`)

A simulated broken release (`real-estate-api:v1.1.0-broken`) that fails on startup with exit code `1` was deployed against the same SQLite volume to simulate a bad production rollout.

```powershell
PS C:\Users\Asus\Desktop\real-estate-backend> docker rm -f realestate-rollback-test
realestate-rollback-test

PS C:\Users\Asus\Desktop\real-estate-backend> docker run -d --name realestate-rollback-test -p 8080:8080 -v real-estate-backend_realestate_data:/app/data real-estate-api:v1.1.0-broken
a4a55b3caafe36de303e4449dd816d8e662f1e7f629c8032582e2943bbd65e35

PS C:\Users\Asus\Desktop\real-estate-backend> docker ps -a --filter "name=realestate-rollback-test"
CONTAINER ID   IMAGE                           COMMAND                  CREATED         STATUS                     PORTS   NAMES
a4a55b3caafe   real-estate-api:v1.1.0-broken   "sh -c 'echo 'CRITIC…"   3 seconds ago   Exited (1) 2 seconds ago           realestate-rollback-test

PS C:\Users\Asus\Desktop\real-estate-backend> docker logs realestate-rollback-test
CRITICAL: Simulated v1.1.0-broken startup failure

PS C:\Users\Asus\Desktop\real-estate-backend> curl.exe -i http://localhost:8080/health
curl: (7) Failed to connect to localhost:8080 after 1 ms: Could not connect to server
```

- **Observation:** Container immediately terminated (`Exited (1)`) and `/health` became unreachable (`curl: (7)`).

---

## 4. Rollback Execution & Recovery (`v1.1.0-broken` → `v1.0.0`)

The broken container was removed and replaced with the last known good image (`real-estate-api:v1.0.0`) without modifying or recreating the SQLite volume (`real-estate-backend_realestate_data`).

```powershell
PS C:\Users\Asus\Desktop\real-estate-backend> docker rm -f realestate-rollback-test
realestate-rollback-test

PS C:\Users\Asus\Desktop\real-estate-backend> docker run -d --name realestate-rollback-test -p 8080:8080 -v real-estate-backend_realestate_data:/app/data real-estate-api:v1.0.0
ee22c0b93cf47c27ebebd058f8a156f5277ddd3bb9a18e80b525c09fa2359f56

PS C:\Users\Asus\Desktop\real-estate-backend> docker ps --filter "name=realestate-rollback-test"
CONTAINER ID   IMAGE                    COMMAND                 CREATED         STATUS                            PORTS                    NAMES
ee22c0b93cf4   real-estate-api:v1.0.0   "dotnet RealEstate.A…"  4 seconds ago   Up 3 seconds (health: starting)   0.0.0.0:8080->8080/tcp   realestate-rollback-test
```

### Post-Rollback Health & SQLite Data Integrity Check
```powershell
PS C:\Users\Asus\Desktop\real-estate-backend> curl.exe -i http://localhost:8080/health
HTTP/1.1 200 OK
Content-Type: application/json; charset=utf-8
Date: Fri, 01 Jan 2027 12:43:42 GMT
Server: Kestrel
Transfer-Encoding: chunked

{"status":"Healthy","timestampUtc":"2027-01-01T12:43:43.2241238Z","database":{"provider":"SQLite","connected":true}}
```

```powershell
PS C:\Users\Asus\Desktop\real-estate-backend> curl.exe -s http://localhost:8080/api/listings
[{"id":1,"title":"Alsancak Seafront 2BR Apartment","description":"Bright two-bedroom apartment within walking distance of the waterfront promenade.","city":"Izmir","address":"101 Sample Promenade Rd, Alsancak, Izmir","listingType":"Rent","imageUrl":"https://picsum.photos/seed/prop-1/800/500","price":1850.0,"currency":"USD","bedrooms":2,"areaSqm":95,"isAvailable":true,"agentId":1,"agentName":"Alex Morgan (Synthetic)","createdAtUtc":"2026-12-01T09:00:00"},{"id":2,"title":"Karsiyaka Modern 3BR Residence",...},{"id":3,"title":"Kadikoy Central Studio Loft",...},...]
```

---

## 5. Summary

| Check | Status | Notes |
| --- | --- | --- |
| Automated Test Suite (`dotnet test`) | **PASS** | 110 / 110 passed, 0 failed, 0 open defects |
| Fault Detection (`v1.1.0-broken`) | **PASS** | Container exited with code `1`; `/health` failed as expected |
| Rollback to `v1.0.0` | **PASS** | Restored `HTTP/1.1 200 OK` on `/health` (`SQLite connected: true`) |
| SQLite Data Persistence | **PASS** | All synthetic listings remained intact on `real-estate-backend_realestate_data` |