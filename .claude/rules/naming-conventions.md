# Quy ước đặt tên

## Commands & Queries (MediatR)
| Loại | Pattern | Ví dụ |
|---|---|---|
| Command | `VerbNounCommand` | `CreateProductCommand`, `PlaceOrderCommand` |
| Query | `GetNounQuery` / `GetNounsQuery` | `GetProductQuery`, `GetProductsQuery` |
| Handler | `*CommandHandler` / `*QueryHandler` | `CreateProductCommandHandler` |

## DTOs
| Loại | Pattern | Ví dụ |
|---|---|---|
| Input (HTTP body) | `VerbNounRequest` | `CreateProductRequest`, `LoginRequest` |
| Output chi tiết | `NounDto` | `ProductDto`, `OrderDto` |
| Output danh sách | `NounListDto` hoặc `NounSummaryDto` | `ProductListDto`, `OrderSummaryDto` |
| Auth response | `AuthResponse` | — |

## Repository & Services
| Loại | Pattern | Ví dụ |
|---|---|---|
| Interface (Domain) | `INounRepository` | `IProductRepository` |
| Implementation (Infra) | `NounRepository` | `ProductRepository` |
| EF Configuration | `NounConfiguration` | `ProductConfiguration` |
| AutoMapper Profile | `NounMappingProfile` | `ProductMappingProfile` |

## Controllers
- Tên: `NounsController` (plural) — `ProductsController`, `CategoriesController`
- Route: `api/[controller]` → auto thành `api/products`, `api/categories`

## Files & Folders
- Mỗi Command/Query + Handler nằm trong cùng folder
- Feature folder: `Features/Products/Commands/`, `Features/Products/Queries/`
- Không dùng `using static`, không dùng `var` cho kiểu không rõ ràng

## Namespaces
Namespace phản ánh đúng folder path:
```
ECommerce.Application.Features.Products.Commands
ECommerce.Infrastructure.Persistence.Repositories
```
