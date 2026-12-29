# Product Backlog - Real Estate Site

| Alan | Deger |
| :--- | :--- |
| Backlog sahibi | 220316043 - Gamze Nur Asiltürk - Product Owner |
| Son guncelleme | 30.12.2026 |
| Oncelik yontemi | Must / Should / Could |
| Gereksinim kaynagi | [`REQUIREMENTS.md`](REQUIREMENTS.md) |

Backlog sirasi urun degerini ve teknik bagimliliklari gosterir. Ustteki tamamlanmamis madde ilk adaydir.

| Sira | ID | User Story | Oncelik | Tahmin | Durum |
| :---: | :--- | :--- | :---: | :---: | :--- |
| 1 | US-01 | Bir ziyaretci olarak hesap olusturmak istiyorum; boylece ilan ve randevu islemlerini yapabilirim. | Must | 5 SP | Backlog |
| 2 | US-02 | Bir kullanici olarak guvenli sekilde giris yapmak istiyorum; boylece hesabima erisebilirim. | Must | 5 SP | Backlog |
| 3 | US-03 | Bir ziyaretci olarak ilanlari listelemek istiyorum; boylece mevcut mulkleri inceleyebilirim. | Must | 5 SP | Backlog |
| 4 | US-04 | Bir ziyaretci olarak ilan detaylarini gormek istiyorum; boylece mulk hakkinda karar verebilirim. | Must | 3 SP | Backlog |
| 5 | US-05 | Bir ziyaretci olarak ilanlari filtrelemek istiyorum; boylece ihtiyacima uygun mulkleri bulabilirim. | Must | 5 SP | Backlog |
| 6 | US-06 | Bir ilan sahibi olarak ilan eklemek ve yonetmek istiyorum; boylece mulkumu yayinlayabilirim. | Must | 8 SP | Backlog |
| 7 | US-07 | Bir kullanici olarak goruntuleme randevusu istemek istiyorum; boylece mulku ziyaret edebilirim. | Must | 8 SP | Backlog |
| 8 | US-08 | Bir kullanici olarak favori ilanlarimi saklamak istiyorum; boylece daha sonra karsilastirabilirim. | Should | 5 SP | Backlog |
| 9 | US-09 | Bir yonetici olarak uygunsuz ilanlari yonetmek istiyorum; boylece platform kalitesini koruyabilirim. | Should | 8 SP | Backlog |
| 10 | US-10 | Bir kullanici olarak haritada ilanlari gormek istiyorum; boylece konuma gore arama yapabilirim. | Could | 8 SP | Backlog |

## Gereksinim Izlenebilirligi

| User Story | Ilgili Gereksinimler |
| :--- | :--- |
| US-01 | REQ-01, NFR-02, NFR-04 |
| US-02 | REQ-02, REQ-14, NFR-03, NFR-04 |
| US-03 | REQ-03, REQ-16, NFR-01, NFR-05 |
| US-04 | REQ-04, REQ-15, NFR-01, NFR-05 |
| US-05 | REQ-05, REQ-16, NFR-01, NFR-04 |
| US-06 | REQ-06, REQ-07, REQ-08, REQ-14, REQ-15, NFR-03, NFR-04 |
| US-07 | REQ-09, REQ-10, REQ-11, REQ-12, REQ-14, REQ-15, NFR-03, NFR-04, NFR-07 |
| US-08 | Sonraki asama - Favoriler |
| US-09 | REQ-13, REQ-14, REQ-15, NFR-03 |
| US-10 | Sonraki asama - Harita entegrasyonu |

NFR-06 ve NFR-08 tum backlog maddeleri icin gecerlidir.

## Kabul Kriterleri

### US-01 - Kullanici Kaydi

- E-posta, ad ve parola zorunludur.
- Gecersiz e-posta icin aciklama mesaji gosterilir.
- Ayni e-posta ile ikinci hesap acilamaz.
- Basarili kayittan sonra kullanici bilgilendirilir.

### US-02 - Kullanici Girisi

- Dogru bilgilerle oturum acilir.
- Hatali bilgilerde hesap bilgisi ifsa edilmeden hata mesaji gosterilir.
- Korumali islemlere giris yapmayan kullanici erisemez.

### US-03 - Ilan Listeleme

- Her kartta baslik, fiyat, konum, ilan turu ve kapak fotografi bulunur.
- Yalnizca aktif ilanlar listelenir.
- Sonuc yoksa anlasilir bos durum mesaji gosterilir.

### US-04 - Ilan Detayi

- Secilen ilanin aciklamasi, fiyati, konumu, temel ozellikleri ve fotograflari gosterilir.
- Bulunamayan ilan icin uygun hata durumu gosterilir.
- Randevu talebi eylemi detay sayfasindan erisilebilir olur.

### US-05 - Ilan Filtreleme

- Kullanici sehir ve satilik/kiralik turunu secebilir.
- Minimum ve maksimum fiyat girilebilir.
- Yalnizca tum aktif filtrelere uyan ilanlar listelenir.
- Filtreler temizlenerek tam listeye donulebilir.

### US-06 - Ilan Yonetimi

- Yetkili kullanici zorunlu alanlarla ilan olusturabilir.
- Kullanici yalnizca kendi ilanini duzenleyebilir veya silebilir.
- Gecersiz veri icin alan bazli hata mesaji gosterilir.
- Basarili islemler ilan listesine yansir.

### US-07 - Goruntuleme Randevusu

- Giris yapan kullanici gelecek bir tarih ve saat secebilir.
- Ayni ilan icin cakisan aktif randevu kabul edilmez.
- Bir randevunun bittigi anda baslayan yeni randevu cakismaz.
- Basarili talebin durumu kullaniciya gosterilir.
- Bekleyen talebin Onayla ve Reddet dugmelerini yalnizca o randevuya atanmis emlak danismani gorur.
- API her iki islemde de emlak danismani rolunu ve randevuya atamayi dogrular. Ilan sahibi olmak tek basina yetki vermez.
- Danisman atanmamissa kimse talebi onaylayamaz veya reddedemez. Yetkisiz islem talebin durumunu degistirmez.

### US-08 - Favoriler

- Giris yapan kullanici ilani favorilere ekleyip cikarabilir.
- Favori durumu sayfa yenilendiginde korunur.
- Kullanici favorilerini tek bir listede gorebilir.

### US-09 - Yonetici Ilan Denetimi

- Yalnizca yonetici rolu denetim ekranina erisebilir.
- Yonetici ilani pasife alabilir ve nedeni kaydedebilir.
- Pasif ilan genel listede gosterilmez.

### US-10 - Harita Gorunumu

- Konum bilgisi olan ilanlar haritada isaretlenir.
- Isaret secildiginde ilanin temel bilgileri gosterilir.
- Konum bilgisi olmayan ilan uygulamada hataya neden olmaz.

## Backlog Bakim Kurali

Gamze Nur Asiltürk her Sprint Planning oncesinde oncelikleri kontrol eder. Yeni talepler dogrudan gelistirmeye alinmaz; once user story, kabul kriteri, tahmin ve oncelik bilgileriyle bu backlog'a eklenir.
