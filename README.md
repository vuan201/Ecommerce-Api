# Ecommerce-Api

RESTful API cho nền tảng thương mại điện tử, xây dựng bằng **.NET 10** theo kiến trúc **Clean Architecture**.

## Tech Stack

| Layer | Công nghệ |
|---|---|
| Framework | ASP.NET Core 10 Web API |
| ORM | Entity Framework Core 10 |
| Database | SQL Server / PostgreSQL / SQLite |
| Cache / Cart | SQL Server |
| CQRS | MediatR 14 |
| Validation | FluentValidation 12 |
| Mapping | AutoMapper 16 |
| Auth | ASP.NET Core Identity + JWT Bearer |
| Storage | Cloudinary |
| Email | SMTP |
| Logging | Serilog (Console + File) |

## Kiến trúc

Clean Architecture 4 lớp với dependency flow một chiều:

```
ECommerce.Domain
    ↑
ECommerce.Application
    ↑
ECommerce.Infrastructure
    ↑
Api
```

```
API/
├── src/
│   ├── ECommerce.Domain/          # Entities, ValueObjects, Interfaces, Exceptions
│   ├── ECommerce.Application/     # CQRS Handlers, DTOs, Validators, Mappings
│   ├── ECommerce.Infrastructure/  # EF Core, Repositories, JWT, Cloudinary, Email
│   └── Api/                       # Controllers, Middleware, Program.cs
└── tests/
    ├── ECommerce.Domain.Tests/
    ├── ECommerce.Application.Tests/
    └── ECommerce.Infrastructure.Tests/
```

## Tính năng

- **Auth**: Đăng ký, đăng nhập, refresh token (single-use rotation), revoke
- **Products**: CRUD, tìm kiếm, lọc theo danh mục / giá / rating / tồn kho, phân trang
- **Categories**: Quản lý danh mục (Admin)
- **Cart**: Giỏ hàng persistent (SQL Server)
- **Orders**: Đặt hàng, xem lịch sử, hủy đơn
- **Users**: Xem & cập nhật profile, upload avatar
- **Images**: Upload lên Cloudinary (avatars, products, banners, categories)

## API Endpoints

| Controller | Route | Auth |
|---|---|---|
| Auth | `POST /api/auth/register` | Public |
| | `POST /api/auth/login` | Public |
| | `POST /api/auth/refresh` | Public |
| | `POST /api/auth/revoke` | Authenticated |
| Users | `GET /api/users/me` | Authenticated |
| | `PUT /api/users/me` | Authenticated |
| | `POST /api/users/me/avatar` | Authenticated |
| Products | `GET /api/products` | Public |
| | `GET /api/products/{id}` | Public |
| | `POST /api/products` | SellerOrAdmin |
| | `PUT /api/products/{id}` | SellerOrAdmin |
| | `DELETE /api/products/{id}` | SellerOrAdmin |
| | `POST /api/products/{id}/images` | SellerOrAdmin |
| Categories | `GET /api/categories` | Public |
| | `POST /api/categories` | AdminOnly |
| Cart | `GET /api/cart` | Authenticated |
| | `POST /api/cart/items` | Authenticated |
| | `PUT /api/cart/items/{productId}` | Authenticated |
| | `DELETE /api/cart/items/{productId}` | Authenticated |
| | `DELETE /api/cart` | Authenticated |
| Orders | `POST /api/orders` | Authenticated |
| | `GET /api/orders` | Authenticated |
| | `GET /api/orders/{id}` | Authenticated |
| | `POST /api/orders/{id}/cancel` | Authenticated |

### Response Format

```json
{
  "success": true,
  "data": { },
  "message": "",
  "errors": []
}
```

## Cài đặt

### Yêu cầu

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server (hoặc PostgreSQL / SQLite)
- Cloudinary account
- SMTP server

### Cấu hình

Tạo file `Api/appsettings.Development.json`:

```json
{
  "DatabaseProvider": "SqlServer",
  "ConnectionStrings": {
    "SqlServer": "Server=localhost;Database=ECommerceDb;Trusted_Connection=True;TrustServerCertificate=True;"
  },
  "Jwt": {
    "SecretKey": "your-secret-key-min-32-chars",
    "Issuer": "ECommerceApi",
    "Audience": "ECommerceClient",
    "AccessTokenExpiryMinutes": 15
  },
  "Cloudinary": {
    "CloudName": "your-cloud-name",
    "ApiKey": "your-api-key",
    "ApiSecret": "your-api-secret"
  },
  "Smtp": {
    "Host": "smtp.gmail.com",
    "Port": 587,
    "UserName": "your-email@gmail.com",
    "Password": "your-app-password",
    "From": "your-email@gmail.com"
  }
}
```

### Chạy Migration

```powershell
$env:DB_PROVIDER="SqlServer"
$env:DB_CONNECTION="Server=localhost;Database=ECommerceDb;Trusted_Connection=True;TrustServerCertificate=True;"

dotnet ef migrations add InitialCreate `
  --project src/ECommerce.Infrastructure `
  --startup-project Api `
  --output-dir Persistence/Migrations/SqlServer
```

### Chạy ứng dụng

```powershell
dotnet run --project Api
```

API sẽ chạy tại `https://localhost:5001`. Swagger UI: `https://localhost:5001/swagger`

### Chạy Tests

```powershell
dotnet test
```

## Thiết kế nổi bật

- **Soft Delete**: Không bao giờ hard delete — interceptor tự chuyển sang `IsDeleted = true`
- **Money Value Object**: Mọi giá tiền dùng `Money` (Amount + Currency), mặc định VND
- **Multi-DB**: Chuyển đổi giữa SQL Server / PostgreSQL / SQLite qua biến `DatabaseProvider`
- **JWT Refresh Rotation**: Mỗi lần dùng refresh token → revoke cũ, cấp mới (lưu IP để audit)
- **Cloudinary Folder Routing**: avatars (300×300) / products (1200×1200) / banners (1920×600)
