# Project Memory — ECommerce API
_Cập nhật: 2026-05-12 (Phase 8.4 HOÀN THÀNH — Password & Email Management)_

---

## Trạng thái hiện tại

**Dự án HOÀN THÀNH Phase 1–7 + Phase 8.1–8.4. Tất cả phases đã hoàn thành.**

Kế hoạch chi tiết → `.claude/plan.md`

### Phase 8 — Authorization System (HOÀN THÀNH)
- [x] **Phase 8.1** — ResourceOwner Policy: Seller chỉ sửa/xóa sản phẩm của mình (ASP.NET Core IAuthorizationService)
- [x] **Phase 8.2** — Admin User Management API: list users, assign/revoke role, ban user
- [x] **Phase 8.3** — Seller Self-Upgrade Flow: Customer nộp đơn, Admin duyệt + **migration chưa chạy**
- [x] **Phase 8.4** — Password & Email Management: change password, forgot/reset, email verification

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

### Phase 8.3 — Seller Self-Upgrade Flow (BUILD PASS: 0 errors)
- `SellerApplicationStatus.cs` enum: Pending, Approved, Rejected
- `SellerApplication.cs` entity (extends AuditableEntity): UserId, BusinessName, Description, Status, RejectionReason, ReviewedAt, ReviewedById — factory `Create()`, methods `Approve(reviewerId)` / `Reject(reviewerId, reason)`
- `ISellerApplicationRepository`: GetByIdAsync (với Include), GetByUserIdAsync (latest by createdAt), GetPagedAsync (filter by status), AddAsync
- `IUnitOfWork`: thêm `ISellerApplicationRepository SellerApplications`
- `SellerApplicationConfiguration.cs`: Table "SellerApplications", HasQueryFilter(!IsDeleted), FK Applicant + ReviewedBy
- `SellerApplicationRepository.cs`: implement đầy đủ
- `ApplicationDbContext`: thêm `DbSet<SellerApplication>`
- `UnitOfWork`: thêm `SellerApplicationRepository`
- `SellerApplicationDto.cs`: Id, UserId, UserName, BusinessName, Description, Status, RejectionReason, ReviewedAt, ReviewedById, ReviewedByName, CreatedAt
- `ApplyForSellerCommand` + Handler: kiểm tra Seller/Admin role + pending/approved existing application
- `ReviewSellerApplicationCommand` + Handler: Approve (gán Seller role qua UserManager) hoặc Reject (cần RejectionReason)
- `GetSellerApplicationsQuery` + Handler (Admin): phân trang + filter theo Status
- `GetMySellerApplicationQuery` + Handler: lấy application mới nhất của current user
- `SellerApplicationsController.cs`: `POST /api/seller-applications`, `GET /api/seller-applications/me`
- `AdminController.cs`: thêm `GET /api/admin/seller-applications`, `PUT /api/admin/seller-applications/{id}/approve`, `PUT /api/admin/seller-applications/{id}/reject`
- ⚠️ **Migration chưa chạy** — cần `dotnet ef migrations add AddSellerApplications`

### Phase 8.4 — Password & Email Management (BUILD PASS: 0 errors)
- `IEmailService`: thêm `SendEmailVerificationAsync(string to, string verificationLink, CancellationToken ct)`
- `SmtpEmailService`: implement method mới
- **DTOs** (`Features/Auth/DTOs/`): `ChangePasswordRequest`, `ForgotPasswordRequest`, `ResetPasswordRequest`, `VerifyEmailRequest`
- **Commands + Handlers** (`Features/Auth/Commands/`):
  - `ChangePasswordCommand/Handler` — `UserManager.ChangePasswordAsync`, inject userId qua command (từ controller)
  - `ForgotPasswordCommand/Handler` — **luôn trả 200**, không leak user existence; dùng `Uri.EscapeDataString` cho token trong link
  - `ResetPasswordCommand/Handler` — `UserManager.ResetPasswordAsync(user, token, newPassword)`, token là raw string từ request body
  - `SendEmailVerificationCommand/Handler` — kiểm tra `user.EmailConfirmed` trước; link dùng `userId` + encoded token
  - `VerifyEmailCommand/Handler` — `UserManager.ConfirmEmailAsync(user, token)`
- **AuthController**: thêm 5 actions, inject `ICurrentUserService` qua primary constructor
  - `POST /api/auth/change-password` — [Authorize]
  - `POST /api/auth/forgot-password` — [AllowAnonymous]
  - `POST /api/auth/reset-password` — [AllowAnonymous]
  - `POST /api/auth/send-verification` — [Authorize]
  - `POST /api/auth/verify-email` — [AllowAnonymous]
- Frontend URL lấy từ config key `AppSettings:ClientBaseUrl` (default `http://localhost:3000`)
- **Không cần migration** — Identity đã có sẵn `EmailConfirmed` + token columns

### Phase 8.2 — Admin User Management API (BUILD PASS: 0 errors)
- `IUserRepository`: thêm `GetPagedAsync` (search + includeDeleted + pagination) và `GetWithProfileForAdminAsync` (bypass soft-delete filter)
- `UserRepository`: implement 2 methods mới với `.IgnoreQueryFilters()` khi `includeDeleted=true`
- `Features/Admin/Users/DTOs/`: `UserListDto`, `UserDetailDto`
- `Features/Admin/Users/Queries/`: `GetUsersQuery` + Handler, `GetUserDetailQuery` + Handler
- `Features/Admin/Users/Commands/`: `AssignRoleCommand`, `RevokeRoleCommand`, `BanUserCommand` + Handlers
- `Api/Controllers/AdminController.cs`: prefix `api/admin`, policy `AdminOnly`
  - `GET /api/admin/users` — phân trang + search + includeDeleted
  - `GET /api/admin/users/{id}` — chi tiết + profile
  - `POST /api/admin/users/{id}/roles` — body `{ "role": "Seller" }`
  - `DELETE /api/admin/users/{id}/roles/{role}`
  - `DELETE /api/admin/users/{id}` — soft ban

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
2. Đọc `.claude/plan.md` để xem Phase 8 đang làm gì
3. Đọc rules/ để hiểu conventions
4. Bắt đầu với Phase 8.1 (ResourceOwner Policy) — không cần migration, fix security gap ngay
