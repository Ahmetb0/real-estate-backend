# Product Acceptance Log

| Alan | Deger |
| :--- | :--- |
| Kayit sahibi | 220316043 - Gamze Nur Asiltürk - Product Owner |
| Olusturma tarihi | 15.12.2026 |
| Son guncelleme | 01.01.2027 |

Bu tablo Product Owner'in urun kabul kararlarini kanitlar. Her satir, calisan ozellik veya surum incelendikten ve kabul kriterleri kontrol edildikten sonra eklenmistir.

| Tarih | Sprint | Issue / Story | Demo / Kanit Baglantisi | Kabul Kriteri Sonucu | PO Karari | Aciklama |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| 01.01.2027 | Sprint 1-2 | SCRUM-11..13, SCRUM-16..21 (Cekirdek kurallar, Auth, Ilan & Randevu API, REQ-12 gec iptal) | Tags `v0.1.1`, `v0.2.0`, `v0.3.0`; PR #1, #5, #9, #10, #12-#17, #20 | Cakisma, bitisik slot, iptal slot salinimi (DEF-03), PBKDF2 giris ve 2 saat gec iptal kurallari tum xUnit testlerinden gecti. | Kabul | Backend cekirdek kurallari (%100 Core coverage) ve temel API akislari beklentiyi karsiliyor. |
| 01.01.2027 | Sprint 3-4 | SCRUM-26..35 (React UI, E2E entegrasyon, AT-01..AT-03, Rollback & Clean-Slate Setup) | Tag `v1.0.0` (`e9d9550e`); `docs/independent_setup_acceptance_evidence_scrum_34.md`, `docs/rollback_drill_evidence_scrum_33.md` | AT-01 (filtreleme), AT-02 (kayit/randevu/cakisma), AT-03 (iptal/gec iptal) ve rollback tatbikati basarili. | Kabul | Temiz kurulumda Docker `/health` 200 OK ve uctan uca kabul senaryolari dogrulandi. |
| 01.01.2027 | Post-S4 | PR #25 (`v1.0.1`), PR #26 (`v1.1.0`), Demo & Audit Hardening (CORS, RBAC, Admin/Agent Ilan Ekleme, Gecmis Tarih/Pasif Ilan Korumasi) | Backend `v1.1.0` + post-audit hardening (125 BE + 77 FE test PASS); `DEF-05` kapali | Ilan ekleme (`POST /api/properties`), Agent ilan sahipligi (`REQ-07`), rol bazli randevu goruntuleme, `/confirm`, `/complete`, gecmis tarih (`400`) & pasif ilan (`409`) korumasi ve auth hata mesajlari (`SCRUM-37`) dogrulandi. | Kosullu Kabul | Akademik MVP demosu icin onaylandi. SRS ile uyumlanmasi gereken kalan acik maddeler (tek emlakci icin iki farkli ilanda ayni saat cakismasi, ilk talep reddetme ucu ve REQ-12 Admin onay yetkisi) Final Rapor Bolum 8.4'te kayda alindi ve sonraki iterasyona ertelendi. |

## Kayit Kurali

- Issue veya story kimligi zorunludur.
- Mumkunse Pull Request, CI sonucu, ekran goruntusu veya demo videosu baglantisi eklenir.
- `Kabul` karari tum zorunlu kriterler karsilandiginda verilir.
- Eksik kriter varsa karar `Red` veya `Kosullu kabul` olarak gerekcesiyle kaydedilir.
- Yeni talep kabul kaydina eklenmez; ayri backlog maddesi acilir.