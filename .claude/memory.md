# Project Memory — ECommerce API
_Cập nhật: 2026-05-11 (Phase 7 hoàn thành — 48 tests pass)_

---

## Trạng thái hiện tại

**Dự án HOÀN THÀNH Phase 1–7. Không còn việc tồn đọng.**

---

## ✅ Đã hoàn thành

### Phase 1 — Scaffolding
- Solution file: `ECommerce.slnx` (KHÔNG phải `.sln`) tại `d:\DEV\Project\E-Commerce\API\`
- 4 projects: Domain, Application, Infrastructure, Api (tại `Api/`, không phải `src/Api/`)
- 3 test projects: Domain.Tests, Application.Tests, Infrastructure.Tests
- Domain + Application dùng `<FrameworkReference Include="Microsoft.AspNetCore.App" />` thay vì NuGet package

### Phase 2 — Domain Layer (BUILD PASS: 0 errors)
**Common:** BaseEntity, AuditableEntity, ValueObject

**Exceptions:** DomainException, NotFoundException, BusinessRuleViolationException, ForbiddenAccessException

**ValueObjects:** Money (VND mặc định, operators +/-/*), PhoneNumber

**Enums:** OrderStatus, PaymentStatus, PaymentMethod, ImageFolder, DiscountType, UserRole

**Entities:**
- Identity: ApplicationUser, UserProfile, Address, RefreshToken
- Catalog: Category, Product, ProductImage, ProductVariant
- Cart: Cart (có `Guid Id` PK), CartItem (có `Guid Id` PK)
- Orders: Order, OrderItem
- Payments: Payment
- Reviews: Review
- Promotions: Coupon

**Interfaces:** IRepository<T>, IUnitOfWork, ICartRepository (SQL), IJwtService, IImageService, IEmailService, + 7 entity repos

### Phase 3 — Application Layer (BUILD PASS: 0 errors)
- Common: PagedResult<T>, ApiResponse<T>, ICurrentUserService, ValidationBehavior, LoggingBehavior
- Features: Auth, Users, Products, Categories, Cart, Orders, Reviews, Coupons (đầy đủ Commands/Queries/Handlers/DTOs/Validators/Mappings)

### Phase 4 — Infrastructure Layer (BUILD PASS: 0 errors)
- ApplicationDbContext, ApplicationDbContextFactory (multi-DB provider)
- AuditableEntityInterceptor (soft delete + timestamps)
- 15 EF Configurations (bao gồm CartConfiguration, CartItemConfiguration)
- SqlCartRepository (thay thế RedisCartRepository — đã xóa)
- 8 specialized repos + UnitOfWork + generic Repository
- JwtService, CloudinaryImageService, SmtpEmailService

### Phase 5 — Api Layer (BUILD PASS: 0 errors)
- GlobalExceptionMiddleware, HttpContextCurrentUserService
- 9 Controllers: Auth, Users, Products, Categories, Cart, Orders, Reviews, Coupons, BaseApiController
- Program.cs với full setup (DI, middleware, Swagger+JWT, CORS, Authorization policies)

### Phase 6 — .claude/ folder
- CLAUDE.md, memory.md, rules/*.md (5 files: architecture, naming, design-decisions, workflow, api-contracts)

### Phase 7 — Migrations & Tests (HOÀN THÀNH)
- ✅ Migration `AddCartToDb` tạo + apply thành công vào SQL Server `ECommerceDb` trên `VUAN201`
- ✅ 18 bảng tạo thành công trong DB
- ✅ **48 tests pass, 0 fail**:
  - `Domain.Tests` (38): MoneyTests (14), OrderTests (7), CouponTests (17)
  - `Application.Tests` (9): PlaceOrderCommandHandlerTests
  - `Infrastructure.Tests` (1): placeholder

---

## Quyết định đặc biệt cần nhớ

| Vấn đề | Quyết định |
|---|---|
| Solution file | `ECommerce.slnx` (KHÔNG phải `.sln`) |
| Api project path | `d:\DEV\Project\E-Commerce\API\Api\` (không phải `src\Api\`) |
| Domain classlib cần IdentityUser | `<FrameworkReference Include="Microsoft.AspNetCore.App" />` trong Domain.csproj + Application.csproj |
| `Cart` namespace = class name | Alias `using CartAggregate = ECommerce.Domain.Entities.Cart.Cart;` trong SqlCartRepository + Order.cs |
| Default currency | VND |
| Money trong EF Core | `OwnsOne()` → columns riêng per entity |
| Cart storage | SQL Server — `SqlCartRepository` inject `ApplicationDbContext`, tự gọi `SaveChangesAsync` |
| ICartRepository | Tách khỏi IUnitOfWork (design decision #4) |
| CartItem FK | Shadow property `"CartId"` — không có trong class |
| Soft delete | Interceptor chuyển Delete→Modified + HasQueryFilter(!IsDeleted) per entity |
| AutoMapper 16 | `services.AddAutoMapper(cfg => cfg.AddMaps(assembly))` |
| CloudinaryImageService | Bỏ `using CloudinaryDotNet.Actions;`, dùng fully-qualified |
| ValidationBehavior | Alias `AppValidationException` tránh xung đột với FluentValidation |
| Api.csproj | Cần `Microsoft.EntityFrameworkCore.Design` để chạy `dotnet ef` |
| ef tools version | EF tools 9.0 cũ hơn runtime 10.0 → warning, không ảnh hưởng |
| Address.Create | `Address` không có public setter — phải dùng `Address.Create(userId, ...)` |

---

## Cách tiếp tục trong phiên mới

1. Đọc memory.md này để nắm context
2. Đọc rules/ để hiểu conventions
3. Dự án đã đủ foundation — các bước tiếp theo tùy yêu cầu mới (thêm feature, integration tests, deploy, v.v.)
