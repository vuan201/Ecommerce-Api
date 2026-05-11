# Workflow — Build, Test, Migration

## Build
```powershell
# Build toàn bộ solution
dotnet build d:\DEV\Project\E-Commerce\API\ECommerce.sln

# Build từng project
dotnet build src/ECommerce.Domain/ECommerce.Domain.csproj
dotnet build src/ECommerce.Application/ECommerce.Application.csproj
```

## Test
```powershell
dotnet test d:\DEV\Project\E-Commerce\API\ECommerce.sln
```

## Migration — SQL Server
```powershell
$env:DB_PROVIDER="SqlServer"
$env:DB_CONNECTION="Server=localhost;Database=ECommerceDb;Trusted_Connection=True;TrustServerCertificate=True;"
dotnet ef migrations add <MigrationName> `
  --project src/ECommerce.Infrastructure `
  --startup-project Api `
  --output-dir Persistence/Migrations/SqlServer
```

## Migration — SQLite (tests)
```powershell
$env:DB_PROVIDER="Sqlite"
$env:DB_CONNECTION="Data Source=ecommerce.db"
dotnet ef migrations add <MigrationName> `
  --project src/ECommerce.Infrastructure `
  --startup-project Api `
  --output-dir Persistence/Migrations/Sqlite
```

## Apply Migration
```powershell
# LUÔN xác nhận với user trước khi chạy lệnh này
dotnet ef database update `
  --project src/ECommerce.Infrastructure `
  --startup-project Api
```

## Thêm Feature mới (checklist)
1. Domain: entity/interface nếu cần mới
2. Application: `Features/{Name}/DTOs/`, `Commands/` hoặc `Queries/`, `Validators/`, `Mappings/`
3. Infrastructure: implement repository nếu interface mới
4. Api: controller action
5. Test: unit test handler

## Ghi nhớ
- Luôn chạy build sau khi thêm file mới để catch lỗi sớm
- `dotnet ef database update` KHÔNG có trong allow list → cần user confirm
