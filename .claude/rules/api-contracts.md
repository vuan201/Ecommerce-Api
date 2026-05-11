# API Contracts

## Response Envelope chuẩn
Mọi endpoint đều trả về `ApiResponse<T>`:
```json
{
  "success": true,
  "data": { ... },
  "message": "Optional message",
  "errors": []
}
```

Error response:
```json
{
  "success": false,
  "data": null,
  "message": "Validation failed.",
  "errors": ["Email is required.", "Password must be at least 8 characters."]
}
```

## Pagination Response
```json
{
  "success": true,
  "data": {
    "items": [...],
    "totalCount": 42,
    "pageNumber": 1,
    "pageSize": 10,
    "totalPages": 5,
    "hasNextPage": true,
    "hasPreviousPage": false
  }
}
```

## HTTP Status Codes
| Exception | Status |
|---|---|
| `ValidationException` | 400 |
| `NotFoundException` | 404 |
| `DomainException` | 422 |
| `BusinessRuleViolationException` | 422 |
| `UnauthorizedAccessException` | 401 |
| `ForbiddenAccessException` | 403 |
| Mọi exception khác | 500 |

## Authentication
Header: `Authorization: Bearer <accessToken>`

## Authorization Policies
| Policy | Roles |
|---|---|
| `AdminOnly` | Admin |
| `SellerOrAdmin` | Seller, Admin |
| `Authenticated` | Bất kỳ user đã đăng nhập |

## Endpoints tổng quan
| Controller | Route | Auth |
|---|---|---|
| AuthController | `POST /api/auth/register` | Anonymous |
| | `POST /api/auth/login` | Anonymous |
| | `POST /api/auth/refresh` | Anonymous |
| | `POST /api/auth/revoke` | Authenticated |
| UsersController | `GET /api/users/me` | Authenticated |
| | `PUT /api/users/me` | Authenticated |
| | `POST /api/users/me/avatar` | Authenticated |
| ProductsController | `GET /api/products` | Public |
| | `GET /api/products/{id}` | Public |
| | `POST /api/products` | SellerOrAdmin |
| | `PUT /api/products/{id}` | SellerOrAdmin |
| | `DELETE /api/products/{id}` | SellerOrAdmin |
| | `POST /api/products/{id}/images` | SellerOrAdmin |
| CategoriesController | `GET /api/categories` | Public |
| | `POST /api/categories` | AdminOnly |
| CartController | `GET /api/cart` | Authenticated |
| | `POST /api/cart/items` | Authenticated |
| | `PUT /api/cart/items/{productId}` | Authenticated |
| | `DELETE /api/cart/items/{productId}` | Authenticated |
| | `DELETE /api/cart` | Authenticated |
| OrdersController | `POST /api/orders` | Authenticated |
| | `GET /api/orders` | Authenticated |
| | `GET /api/orders/{id}` | Authenticated |
| | `POST /api/orders/{id}/cancel` | Authenticated |

## Query Parameters (Products)
```
GET /api/products?searchTerm=ao&categoryId=...&minPrice=50000&maxPrice=500000
    &minRating=4&inStockOnly=true&sortBy=price&descending=false
    &pageNumber=1&pageSize=20
```
