# Kiến trúc — Clean Architecture

## Dependency Graph (bất biến)
```
ECommerce.Domain          ← không tham chiếu ai
ECommerce.Application  →  ECommerce.Domain
ECommerce.Infrastructure → ECommerce.Domain + ECommerce.Application
Api                    →  ECommerce.Infrastructure
```

## Cấu trúc thư mục

```
d:\DEV\Project\E-Commerce\API\
├── ECommerce.sln
├── src\
│   ├── ECommerce.Domain\
│   │   ├── Common\           BaseEntity, AuditableEntity, ValueObject
│   │   ├── Entities\         Identity/, Catalog/, Cart/, Orders/, Payments/, Reviews/, Promotions/
│   │   ├── Enums\
│   │   ├── ValueObjects\     Money, PhoneNumber
│   │   ├── Interfaces\
│   │   │   ├── Repositories\ IRepository<T>, IUnitOfWork, ICartRepository (Redis-only)...
│   │   │   └── Services\     IJwtService, IImageService, IEmailService
│   │   └── Exceptions\
│   ├── ECommerce.Application\
│   │   ├── Common\           Models/, Interfaces/, Exceptions/, Behaviors/
│   │   ├── Features\
│   │   │   ├── Auth\         Commands/, DTOs/, Validators/
│   │   │   ├── Products\     Commands/, Queries/, DTOs/, Validators/, Mappings/
│   │   │   ├── Categories\
│   │   │   ├── Cart\
│   │   │   ├── Orders\
│   │   │   ├── Reviews\
│   │   │   ├── Coupons\
│   │   │   └── Users\
│   │   └── DependencyInjection.cs
│   ├── ECommerce.Infrastructure\
│   │   ├── Persistence\
│   │   │   ├── ApplicationDbContext.cs
│   │   │   ├── ApplicationDbContextFactory.cs
│   │   │   ├── Configurations\
│   │   │   ├── Repositories\
│   │   │   └── Interceptors\
│   │   ├── Redis\
│   │   ├── Cloudinary\
│   │   ├── Identity\
│   │   ├── Email\
│   │   └── DependencyInjection.cs
│   └── Api\
│       ├── Controllers\
│       ├── Middleware\
│       ├── Extensions\
│       └── Program.cs
└── tests\
    ├── ECommerce.Domain.Tests\
    ├── ECommerce.Application.Tests\
    └── ECommerce.Infrastructure.Tests\
```

## Quy tắc không được vi phạm
- Domain KHÔNG được có using đến Application, Infrastructure, hoặc Api
- Application KHÔNG được có using đến Infrastructure hoặc Api
- Controller KHÔNG được trả về Entity trực tiếp — phải qua DTO
- Business logic KHÔNG được đặt trong Controller — chỉ trong Handler

## DI Registration
```csharp
// Program.cs
builder.Services.AddApplication();       // Application/DependencyInjection.cs
builder.Services.AddInfrastructure(config); // Infrastructure/DependencyInjection.cs
```

## csproj quan trọng
Domain và Application phải có:
```xml
<FrameworkReference Include="Microsoft.AspNetCore.App" />
```
Lý do: cần IdentityUser<Guid> mà không phải NuGet package standalone.
