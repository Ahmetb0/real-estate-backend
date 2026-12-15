# Technology Decision Record

| Alan | Deger |
| :--- | :--- |
| Karar sahibi | Gelistirme ekibi; kapsam onayi 220316043 - Gamze Nur Asiltürk - Product Owner |
| Tarih | 15.12.2026 |
| Durum | .NET + React esas alinmistir |

## Baglam

Proje, bir web arayuzu ile ilan ve randevu is kurallarini sunan bir backend servisinden olusacaktir. Ders gereksinimleri, ekip deneyimi, teslim suresi ve test edilebilirlik teknoloji kararinda dikkate alinmistir.

## Karar

- Backend: C# / .NET Web API
- Frontend: React
- API iletisim bicimi: HTTP ve JSON
- Kaynak kontrolu: Git ve GitHub
- Is takibi: Jira veya GitHub Projects
- Otomatik kontrol: GitHub Actions

## Gerekce

- Mevcut repository `.NET` cozum ve test projeleri icermektedir.
- .NET, katmanli backend gelistirme ve otomatik test icin uygundur.
- React, tekrar kullanilabilir bilesenlerle responsive web arayuzu gelistirmeyi destekler.
- Ayrik frontend ve backend yapisi ekipteki rol dagilimiyla uyumludur.

## FastAPI Alternatifi

Python FastAPI, gelistirme hizi nedeniyle alternatif olarak degerlendirilebilir. Ancak bu gecis yalnizca ogretim elemaninin acik onayi, ekip karari ve mevcut kod/test/dokumantasyon gecis maliyetinin degerlendirilmesi sonrasinda yapilabilir.

## Degisiklik Kosullari

Teknoloji degisikligi icin asagidaki kayitlar zorunludur:

- Ogretim elemani onayi
- Ekip karar tarihi ve katilimcilar
- Mevcut islere etki analizi
- Yeni teslim plani
- Product Backlog ve Definition of Done guncellemesi

Bu kosullar saglanmadan ana teknoloji `.NET + React` olarak kalir.
