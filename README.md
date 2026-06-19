# Smart Warehouse Management

Akıllı depo yönetimi için geliştirilmiş, .NET 9 Web API ve React 18 + TypeScript + Material UI tabanlı tek sayfa uygulaması.

## İçindekiler

- [Özet - Ne Yapıldı](#özet---ne-yapıldı)
- [Proje Amacı](#proje-amacı)
- [Özellikler](#özellikler)
- [Mimari ve Mimari Kararlar](#mimari-ve-mimari-kararlar)
- [Teknoloji Yığını](#teknoloji-yığını)
- [Veritabanı Şeması](#veritabanı-şeması)
- [Multi-Tenant ve Güvenlik Yaklaşımı](#multi-tenant-ve-güvenlik-yaklaşımı)
- [Birim ve Miktar Kontrolü](#birim-ve-miktar-kontrolü)
- [API Referansı](#api-referansı)
- [Projeyi Çalıştırma](#projeyi-çalıştırma)
- [Kodda Güncellenmesi Gereken Yerler](#kodda-güncellenmesi-gereken-yerler)
- [Karşılaşılan Sorunlar ve Çözümler](#karşılaşılan-sorunlar-ve-çözümler)
- [Çalışma Raporu](#çalışma-raporu)

## Özet - Ne Yapıldı

Bu projede ürün tanımlama, depo lokasyonu yönetimi, stok giriş/çıkış işlemleri ve server-side sayfalama destekli stok takibi yapılabilen bir akıllı depo yönetim sistemi geliştirildi.

Backend tarafında .NET 9 Web API, Entity Framework Core ve MSSQL kullanıldı. Frontend tarafında React 18, TypeScript ve Material UI ile tek sayfalık bir operasyon ekranı hazırlandı.

## Proje Amacı

Projenin amacı, farklı şirketlere ait depo verilerini birbirinden ayırarak güvenli şekilde yönetebilen, stok hareketlerini takip edebilen ve kullanıcıya sade bir arayüz üzerinden depo operasyonlarını yaptırabilen bir sistem oluşturmaktır.

Temel senaryo:

1. Sisteme ürün tanımlanır.
2. Tanımlanan ürün depoya giriş yapılır.
3. Depodaki ürün depodan çıkış yapılır.
4. Güncel stok durumu tablo üzerinden izlenir.

## Özellikler

- Ürün ekleme, düzenleme ve soft delete
- Depo lokasyonu ekleme, düzenleme ve soft delete
- Depoya stok girişi
- Depodan stok çıkışı
- Son stok hareketlerini görüntüleme
- Özet bilgi kartları
- Server-side pagination
- Arama ve birim filtresi
- CompanyId bazlı multi-tenant veri ayrımı
- MSSQL üzerinde EF Core Migration desteği
- Miktar ve birim bazlı validasyon
- PUT ve DELETE kullanmadan POST tabanlı update/delete endpointleri

## Mimari ve Mimari Kararlar

Proje, katmanlı mimariye uygun şekilde tasarlanmıştır:

```text
Controller -> Manager -> Repository -> Entity / DbContext
```

Katmanların sorumlulukları:

- `Controller`: HTTP endpointlerini karşılar.
- `Manager`: İş kuralları ve validasyonları içerir.
- `Repository`: Entity Framework Core ile veritabanı işlemlerini yapar.
- `Entity`: Veritabanı tablolarını temsil eder.
- `DbContext`: EF Core veritabanı bağlantı ve model yapılandırmasını yönetir.

Güncelleme işlemlerinde production gereksinimine uygun olarak `EntityState.Modified` kullanılmıştır. Silme işlemleri fiziksel silme olarak değil, `IsDeleted` alanı üzerinden soft delete olarak yapılır.

## Teknoloji Yığını

| Katman | Teknoloji |
|---|---|
| Backend | .NET 9, ASP.NET Core Web API |
| ORM | Entity Framework Core |
| Veritabanı | Microsoft SQL Server |
| Frontend | React 18, TypeScript |
| UI | Material UI |
| HTTP Client | Axios |
| Build Tool | Vite |
| API Dokümantasyonu | Swagger / Swashbuckle |

## Veritabanı Şeması

Temel tablolar:

| Tablo | Açıklama |
|---|---|
| `Products` | Ürün bilgilerini tutar. |
| `WarehouseLocations` | Depo bölgesi, koridor ve raf bilgilerini tutar. |
| `InventoryStocks` | Ürünlerin lokasyon bazlı mevcut stoklarını tutar. |
| `InventoryTransactions` | Stok giriş ve çıkış hareketlerini tutar. |

Tüm entity modellerinde ortak alanlar bulunur:

```text
Id
CompanyId
IsDeleted
CreatedAt
UpdatedAt
```

EF Core Migration dosyaları proje içinde yer almaktadır:

```text
SmartWarehouse.Api/Migrations
```

## Multi-Tenant ve Güvenlik Yaklaşımı

Sistemde her kaydın `CompanyId` alanı vardır. Listeleme, detay, güncelleme, silme ve stok hareketi işlemlerinde CompanyId kontrolü yapılır.

Kurallar:

- `CompanyId` eksikse 400 Bad Request döner.
- `CompanyId` uyuşmuyorsa 403 Forbidden döner.
- Bir şirket başka şirketin verisini okuyamaz veya değiştiremez.
- Silinen kayıtlar listeleme sorgularına dahil edilmez.

## Birim ve Miktar Kontrolü

Stok miktarı sadece sayısal değer kabul eder. Birim seçenekleri kontrollü şekilde sınırlandırılmıştır:

```text
Adet
Kg
Lt
Koli
Paket
Metre
```

Kontrol mantığı:

- `Adet`, `Koli`, `Paket`: Tam sayı olmalıdır.
- `Kg`, `Lt`, `Metre`: Ondalıklı değer kabul eder.
- Ürün birimi ile stok hareketi birimi uyuşmalıdır.
- Stok çıkışında yetersiz stok varsa işlem reddedilir.

## API Referansı

Temel endpointler:

### Ürün

```http
GET  /api/products/paged
GET  /api/products/by-company/{companyId}
GET  /api/products/{id}?companyId={companyId}
POST /api/products/create
POST /api/products/update
POST /api/products/delete
```

### Lokasyon

```http
GET  /api/locations/by-company/{companyId}
POST /api/locations/create
POST /api/locations/update
POST /api/locations/delete
```

### Stok

```http
GET  /api/inventory/summary
GET  /api/inventory/stocks
GET  /api/inventory/transactions/recent
POST /api/inventory/entry
POST /api/inventory/exit
```

Swagger arayüzü:

```text
http://localhost:5045/swagger/index.html
```

## Projeyi Çalıştırma

### Backend

Proje kök dizinindeyken:

```powershell
dotnet restore SmartWarehouse.Api\SmartWarehouse.Api.csproj
dotnet ef database update --project SmartWarehouse.Api\SmartWarehouse.Api.csproj --startup-project SmartWarehouse.Api\SmartWarehouse.Api.csproj
dotnet run --project SmartWarehouse.Api\SmartWarehouse.Api.csproj --launch-profile http
```

Backend varsayılan adresi:

```text
http://localhost:5045
```

### Frontend

Yeni bir terminalde:

```powershell
cd SmartWarehouse.Web
npm install
npm run dev
```

Frontend varsayılan adresi:

```text
http://127.0.0.1:5173/
```

## Kodda Güncellenmesi Gereken Yerler

MSSQL bağlantı cümlesi aşağıdaki dosyadan değiştirilebilir:

```text
SmartWarehouse.Api/appsettings.json
```

Varsayılan bağlantı:

```json
"DefaultConnection": "Server=localhost;Database=SmartWarehouseManagementDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
```

Frontend API adresi aşağıdaki dosyada varsayılan olarak tanımlıdır:

```text
SmartWarehouse.Web/src/api.ts
```

Farklı API adresi için `VITE_API_URL` ortam değişkeni kullanılabilir.

## Karşılaşılan Sorunlar ve Çözümler

| Sorun | Çözüm |
|---|---|
| 5045 portu kullanımda hatası | Portu kullanan eski süreç kapatılıp backend tekrar başlatıldı. |
| `esbuild` script uyarısı | Gerekli script onayı verilerek frontend build alındı. |
| Yeni stok kaydı state hatası | Yeni kayıtta `Add`, mevcut kayıtta `EntityState.Modified` kullanılacak şekilde ayrım yapıldı. |
| Türkçe karakterli demo verilerde terminal encoding sorunu | Demo veriler sade karakterlerle girildi, uygulama üzerinden düzenlenebilir bırakıldı. |

## Çalışma Raporu

PDF gereksinimi kapsamında proje kök dizininde `CALISMA_RAPORU.md` dosyası bulunmaktadır. Bu dosyada yapılan işler, kullanılan teknolojiler, mimari kararlar, karşılaşılan sorunlar ve yapay zeka kullanım bilgisi özetlenmiştir.
