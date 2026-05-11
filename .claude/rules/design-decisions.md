# Quyết định thiết kế

## 1. FrameworkReference thay vì NuGet cho Identity
**Vấn đề:** Domain classlib cần `IdentityUser<Guid>` nhưng `Microsoft.AspNetCore.Identity.Core` không tồn tại trên NuGet.
**Quyết định:** Dùng `<FrameworkReference Include="Microsoft.AspNetCore.App" />` trong Domain.csproj và Application.csproj.
**Hệ quả:** Cả Domain và Application đều có thể dùng namespace `Microsoft.AspNetCore.Identity`.

## 2. Soft Delete — Interceptor + Query Filter
**Không bao giờ hard delete** các AuditableEntity.
- `AuditableEntityInterceptor` tự động chuyển `EntityState.Deleted` → `EntityState.Modified` + set `IsDeleted=true`
- Mỗi `IEntityTypeConfiguration` có `builder.HasQueryFilter(e => !e.IsDeleted)`
- Admin xem deleted records → dùng `.IgnoreQueryFilters()` trong specialized repo method

## 3. Money — Value Object (Owned Entity)
- Tất cả giá tiền dùng `Money` (không dùng `decimal` raw)
- EF Core map thành owned entity: `builder.OwnsOne(p => p.BasePrice, m => { m.Property(x => x.Amount).HasColumnName("Price").HasPrecision(18,2); m.Property(x => x.Currency)... })`
- Default currency: **VND** (không phải USD)

## 4. ICartRepository tách khỏi IUnitOfWork
- `ICartRepository` không nằm trong `IUnitOfWork`
- Lý do: Cart dù đã chuyển sang SQL Server vẫn giữ tách khỏi IUnitOfWork — `SqlCartRepository` tự gọi `SaveChangesAsync` trực tiếp
- DI: `services.AddScoped<ICartRepository, SqlCartRepository>()`

## 5. Cart — SQL Server
- `Cart` có `Guid Id` (PK) + `UserId` unique index — không extends `BaseEntity`/`AuditableEntity`
- `CartItem` có `Guid Id` (PK), FK tới Cart qua shadow property `CartId` (cascade delete)
- `SqlCartRepository` inject `ApplicationDbContext` trực tiếp, tự call `SaveChangesAsync`
- Cart tồn tại indefinitely (không có TTL)
- `SaveCartAsync(Cart, CancellationToken)` — không còn `TimeSpan? expiry` param

## 6. JWT — Refresh Token Rotation
- Access token: 15 phút, HS256
- Refresh token: random 64 bytes base64, lưu DB bảng `RefreshTokens`
- **Single-use**: Mỗi lần dùng refresh token → revoke token cũ, issue token mới
- Lưu `CreatedByIp`, `RevokedByIp` để audit

## 7. Cloudinary — Folder Routing
```csharp
private static readonly Dictionary<ImageFolder, string> FolderMap = new()
{
    [ImageFolder.Avatars]    = "avatars",    // 300x300, face crop
    [ImageFolder.Products]   = "products",   // 1200x1200, quality auto
    [ImageFolder.Banners]    = "banners",    // 1920x600, fill crop
    [ImageFolder.Categories] = "categories",
};
```
- Mỗi entity lưu cả `Url` (full HTTPS URL) và `PublicId` (để xóa ảnh cũ)
- Khi update ảnh: xóa PublicId cũ trên Cloudinary trước, rồi upload mới

## 8. Cart namespace alias trong Order.cs
```csharp
using CartAggregate = ECommerce.Domain.Entities.Cart.Cart;
```
Lý do: namespace và class đều tên `Cart` → compiler nhầm.

## 9. Multi-DB Provider
Routing tại DI registration trong Infrastructure:
```csharp
var dbProvider = config["DatabaseProvider"] ?? "SqlServer";
// "SqlServer" | "PostgreSQL" | "Sqlite"
```
Migrations chạy độc lập per-provider qua `IDesignTimeDbContextFactory` đọc env var `DB_PROVIDER`.

## 10. ICurrentUserService
- Interface khai báo ở **Application** layer
- Implementation `HttpContextCurrentUserService` ở **Api** layer
- Đọc UserId từ claim `ClaimTypes.NameIdentifier` (là Guid)
