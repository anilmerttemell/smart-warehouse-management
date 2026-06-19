# Smart Warehouse Management

Akilli depo yonetimi icin gelistirilmis .NET 9 Web API ve React 18 + TypeScript + Material UI tabanli tek sayfa uygulamasi.

## Ozellikler

- Urun tanimlama, duzenleme ve soft delete
- Depo lokasyonu tanimlama, duzenleme ve soft delete
- Depoya stok girisi ve depodan stok cikisi
- CompanyId bazli multi-tenant veri ayrimi
- Server-side pagination, arama ve birim filtresi
- Miktar/birim validasyonu
- MSSQL + Entity Framework Core Migration
- Katmanli mimari: Controller -> Manager -> Repository -> Entity

## Teknolojiler

- Backend: .NET 9, ASP.NET Core Web API
- ORM: Entity Framework Core
- Veritabani: Microsoft SQL Server
- Frontend: React 18, TypeScript, Material UI
- Build: Vite

## Calistirma

Backend:

```powershell
dotnet restore SmartWarehouse.Api\SmartWarehouse.Api.csproj
dotnet ef database update --project SmartWarehouse.Api\SmartWarehouse.Api.csproj --startup-project SmartWarehouse.Api\SmartWarehouse.Api.csproj
dotnet run --project SmartWarehouse.Api\SmartWarehouse.Api.csproj --launch-profile http
```

Frontend:

```powershell
cd SmartWarehouse.Web
npm install
npm run dev
```

Backend varsayilan adresi:

```text
http://localhost:5045
```

Frontend varsayilan adresi:

```text
http://127.0.0.1:5173/
```

## Not

Proje ilk acildiginda varsayilan sirket adi `ACME-LOJISTIK` olarak gelir.
