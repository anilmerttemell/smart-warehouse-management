# Akilli Depo Yonetimi - Calisma Raporu

## Kisa Ozet

Bu projede akilli depo yonetimi icin .NET 9 tabanli bir backend API ve React + TypeScript + Material UI tabanli tek sayfa frontend arayuzu gelistirildi. Sistem; urun tanimlama, depo lokasyonu tanimlama, depoya stok girisi, depodan stok cikisi, stok listeleme, arama, filtreleme ve sayfalama akislarini kapsamaktadir.

Uygulama multi-tenant yapida tasarlanmistir. Her kayit `CompanyId` ile iliskilendirilir ve sirket bazli veri ayrimi saglanir. Silme islemleri fiziksel silme yerine `IsDeleted` alani ile soft delete olarak yapilir.

Ek olarak miktar/adet alani sadece sayisal deger kabul edecek sekilde tasarlanmistir. Birim secimi `Adet`, `Kg`, `Lt`, `Koli`, `Paket`, `Metre` gibi seceneklerle sinirlandirilmistir. `Adet`, `Koli` ve `Paket` icin tam sayi kontrolu; `Kg`, `Lt` ve `Metre` icin ondalikli deger destegi uygulanmistir.

## Kullanilan Teknolojiler

- Backend: .NET 9.0, ASP.NET Core Web API
- ORM: Entity Framework Core 9.0.17
- Veritabani: Microsoft SQL Server
- Frontend: React 18, TypeScript
- UI Kutuphanesi: Material UI
- HTTP Client: Axios
- Build Araci: Vite
- API Dokumantasyonu: Swagger / Swashbuckle

## Mimari Kararlar

Proje, istenen katmanli mimariye uygun olarak asagidaki yapiyla gelistirildi:

```text
Controller -> Manager -> Repository -> Entity / DbContext
```

- `Controller` katmani HTTP endpointlerini yonetir.
- `Manager` katmani is kurallarini ve validasyonlari icerir.
- `Repository` katmani Entity Framework Core ile veritabani islemlerini yapar.
- `Entity` ve `DbContext` katmani veritabani modelini temsil eder.

Mimari iskelet ve veritabani ana yapisi tarafimdan olusturulmustur. Daha sonraki gelistirme, eksiklerin tamamlanmasi, frontend arayuzunun genisletilmesi, validasyonlarin uygulanmasi ve kontrol sureclerinde yapay zeka destegi kullanilmistir.

## Veritabani Tasarimi

Veritabani Microsoft SQL Server uzerinde Entity Framework Core Migration ile olusturulmustur. Temel tablolar sunlardir:

- `Products`: Urun bilgilerini tutar.
- `WarehouseLocations`: Depo bolgesi, koridor ve raf bilgilerini tutar.
- `InventoryStocks`: Urunlerin lokasyon bazli mevcut stok miktarlarini tutar.
- `InventoryTransactions`: Stok giris ve cikis hareketlerini kaydeder.

Tum entity siniflari ortak `BaseEntity` yapisindan gelir ve asagidaki alanlari icerir:

- `Id`
- `CompanyId`
- `IsDeleted`
- `CreatedAt`
- `UpdatedAt`

Bu sayede hem multi-tenant veri ayrimi hem de soft delete davranisi merkezi bir yapiyla saglanmistir.

## Teknik Kurallara Uyum

- PUT ve DELETE HTTP metodlari kullanilmadi.
- Guncelleme ve silme islemleri POST endpointleriyle yapildi.
- Her endpointte `CompanyId` kontrolu uygulandi.
- `CompanyId` eksikse 400 Bad Request donulur.
- `CompanyId` uyusmazsa 403 Forbidden donulur.
- Tum veritabani islemleri Entity Framework Core ile yapildi.
- Raw SQL, Dapper, `SqlCommand`, `SqlConnection` kullanilmadi.
- Guncelleme islemlerinde `EntityState.Modified` kullanildi.
- Listeleme endpointlerinde server-side pagination uygulandi.
- Arama ve birim filtresi desteklendi.
- Frontend request body alanlari PascalCase gonderilecek sekilde hazirlandi.
- Backend response PascalCase doner, frontend tarafinda camelCase modellere donusturulur.

## Frontend Arayuzu

Frontend tek sayfa olarak gelistirildi. Arayuzde su bolumler bulunur:

- Ozet bilgi kartlari
- Server-side pagination destekli stok tablosu
- Arama alani
- Birim filtresi
- Urun ekleme ve duzenleme modali
- Lokasyon ekleme ve duzenleme modali
- Stok giris ve cikis modali
- Silme onay modali
- Son stok hareketleri paneli

Sayfa ilk acildiginda varsayilan sirket olarak `ACME-LOJISTIK` secili gelir.

## Karsilasilan Sorunlar ve Cozumler

- Port cakismasi nedeniyle backend bazen `5045` portunda baslatilamadi. Portu kullanan eski surec kapatilarak uygulama yeniden calistirildi.
- Frontend paket kurulumunda `esbuild` icin script onay uyarisi alindi. Gerekli onay verilerek build islemi tamamlandi.
- Demo veri girisinde terminal karakter kodlamasi nedeniyle Turkce karakterlerde sorun yasanabildi. Uygulama uzerinden duzenleme yapilabilecek sekilde veri yapisi korunmustur.
- Yeni stok satiri olusturulurken ve mevcut stok guncellenirken EF Core state yonetimi ayrildi; yeni kayitlarda `Add`, mevcut kayitlarda `EntityState.Modified` kullanildi.

## Yapay Zeka Kullanimi

Projenin mimari iskeleti ve veritabani ana yapisi tarafimdan olusturulmustur. Yapay zeka; gereksinimlerin kontrol edilmesi, kodun gelistirilmesi, frontend arayuzunun iyilestirilmesi, validasyonlarin uygulanmasi, test senaryolarinin denenmesi, hata ayiklama ve raporlama asamalarinda destek amacli kullanilmistir.

## Sonuc

Proje, PDF dokumaninda belirtilen temel teknik gereksinimleri karsilayacak sekilde tamamlanmistir. Sistem MSSQL veritabani ile calisir, EF Core Migration icerir, katmanli mimariyi uygular, multi-tenant veri guvenligini destekler ve frontend tarafinda tek sayfalik kullanilabilir bir depo yonetimi arayuzu sunar.
