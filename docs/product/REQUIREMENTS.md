# Software Requirements - Real Estate Site

| Alan | Deger |
| :--- | :--- |
| Dokuman sahibi | 220316043 - Gamze Nur Asiltürk - Product Owner |
| Son guncelleme | 30.12.2026 |
| Surum | 1.1 |
| Durum | Ekip onayina hazir |

Bu dokuman MVP icin sistemin yerine getirmesi gereken fonksiyonel ve fonksiyonel olmayan gereksinimleri tanimlar. Kapsam degisiklikleri Product Backlog'a eklenmeden gelistirmeye alinmaz.

## Gereksinim Degisiklikleri

**30.12.2026 - REQ-12 (US-07).** Ayni talep icin celisen kararlarin onune gecmek amaciyla ilk onay ve ret yetkisi randevuya atanmis emlak danismaniyla sinirlandirildi. US-07 kabul kriterleri API yetki kontrolunu ve arayuzdeki islem dugmelerini kapsayacak sekilde guncellendi. SCRUM-19 kapsamindaki gec iptal kurallari degismedi.

## Fonksiyonel Gereksinimler

| ID | Gereksinim | Oncelik |
| :--- | :--- | :---: |
| REQ-01 | Kullanici ad, e-posta ve parola ile kayit olabilmelidir. | Must |
| REQ-02 | Kullanici sisteme giris ve sistemden cikis yapabilmelidir. | Must |
| REQ-03 | Kullanici aktif satilik ve kiralik ilanlari listeleyebilmelidir. | Must |
| REQ-04 | Kullanici ilanin aciklamasini, fiyatini, konumunu, temel ozelliklerini ve fotograflarini gorebilmelidir. | Must |
| REQ-05 | Ilanlar sehir, minimum-maksimum fiyat ve satilik/kiralik turune gore filtrelenebilmelidir. | Must |
| REQ-06 | Yetkili kullanici yeni ilan olusturabilmelidir. | Must |
| REQ-07 | Ilan sahibi yalnizca kendi ilanlarini duzenleyebilmeli ve silebilmelidir. | Must |
| REQ-08 | Ilana baslik, aciklama, fiyat, sehir, adres, ilan turu ve fotograf bilgileri eklenebilmelidir. | Must |
| REQ-09 | Giris yapan kullanici bir ilani goruntulemek icin gelecek tarih ve saat secerek randevu talep edebilmelidir. | Must |
| REQ-10 | Sistem ayni ilan icin cakisan aktif randevularin olusturulmasini engellemelidir. | Must |
| REQ-11 | Kullanici kendi randevularini gorebilmeli ve izin verilen kosullarda iptal edebilmelidir. | Must |
| REQ-12 | Bekleyen bir randevu talebini yalnizca o randevuya atanmis emlak danismani onaylayabilmeli veya reddedebilmelidir. | Must |
| REQ-13 | Yonetici uygunsuz veya gecersiz ilanlari pasif hale getirebilmelidir. | Should |
| REQ-14 | Kullanici yalnizca rolunun ve sahipliginin izin verdigi islemleri yapabilmelidir. | Must |
| REQ-15 | Basarili ve hatali islemlerde kullaniciya anlasilir sonuc mesaji gosterilmelidir. | Must |
| REQ-16 | Listeleme veya filtreleme sonucu bulunmadiginda uygun bos durum mesaji gosterilmelidir. | Must |

## Fonksiyonel Olmayan Gereksinimler

| ID | Gereksinim | Oncelik |
| :--- | :--- | :---: |
| NFR-01 | Arayuz mobil, tablet ve masaustu ekranlarda kullanilabilir olmalidir. | Must |
| NFR-02 | Parolalar acik metin olarak saklanmamali, guvenli bir parola hash algoritmasiyla korunmalidir. | Must |
| NFR-03 | Korumali API islemlerinde kimlik dogrulama ve yetkilendirme uygulanmalidir. | Must |
| NFR-04 | Zorunlu alanlar ve kullanici girdileri hem istemci hem sunucu tarafinda dogrulanmalidir. | Must |
| NFR-05 | Temel listeleme ve detay islemleri normal kullanim kosullarinda kabul edilebilir yanit suresi sunmalidir. | Should |
| NFR-06 | Kod degisiklikleri feature branch ve Pull Request uzerinden, ekip incelemesiyle birlestirilmelidir. | Must |
| NFR-07 | Temel is kurallari otomatik testlerle dogrulanmali ve CI kontrolleri basarili olmalidir. | Must |
| NFR-08 | Uygulama backend icin .NET Web API, frontend icin React kullanilarak gelistirilmelidir. | Must |

## Kapsam Disi / Sonraki Asama

- Favorilere ilan ekleme
- Harita entegrasyonu
- Canli mesajlasma
- Online odeme ve abonelik
- Yapay zeka ile fiyat tahmini
- Gelismis yonetici raporlari
- Native mobil uygulama

Bu maddeler ekip karariyla Product Backlog'da `Should` veya `Could` olarak tutulabilir; MVP'nin kabul edilmesi icin zorunlu degildir.

## Gereksinim Kabul Kurali

- Her gereksinim en az bir user story veya teknik gorevle eslestirilir.
- User story kabul kriterleri gelistirme baslamadan once netlestirilir.
- Tamamlanan is calisan uygulama uzerinden demo edilir.
- Product Owner kabul karari `PRODUCT_ACCEPTANCE_LOG.md` dosyasina kaydedilir.
- Yeni veya degisen gereksinimler tarih, gerekce ve backlog etkisiyle kaydedilir.
