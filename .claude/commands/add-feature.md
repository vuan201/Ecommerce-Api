---
description: Scaffold a new feature following the Clean Architecture pattern of this project
argument-hint: FeatureName (e.g., Wishlist, Notifications)
---

Add a new feature called "$ARGUMENTS" to the ECommerce API.

## Before creating files
Read these files to understand the existing pattern:
- `.claude/rules/architecture.md`
- `.claude/rules/naming-conventions.md`
- `.claude/rules/design-decisions.md`
- `src/ECommerce.Application/Features/Products/` (reference implementation)

## Create in this order

### 1. Application/Features/$ARGUMENTS/DTOs/
- `{Name}Dto.cs` — output DTO
- `{Name}ListDto.cs` — lightweight list DTO (if applicable)
- `Create{Name}Request.cs` — input DTO
- `Update{Name}Request.cs` — input DTO (if applicable)

### 2. Application/Features/$ARGUMENTS/Commands/ or Queries/
- One file per Command/Query + one file per Handler
- Commands mutate state, Queries return data

### 3. Application/Features/$ARGUMENTS/Validators/
- FluentValidation validator for each Command

### 4. Application/Features/$ARGUMENTS/Mappings/
- `{Name}MappingProfile.cs` inheriting `Profile`
- Map Entity → Dto AND Entity → ListDto

### 5. Api/Controllers/
- Add actions to existing controller OR create new `{Names}Controller.cs`
- Use `OkResult()` helper from BaseApiController

### 6. Tests/
- `tests/ECommerce.Application.Tests/Features/$ARGUMENTS/`
- Mock IUnitOfWork, IMapper with Moq

## Rules
- NEVER return Entity directly from handler — always map to DTO first
- NEVER put business logic in controllers
- ALWAYS add FluentValidation validator for commands with user input
- Commands that need current user → inject `ICurrentUserService`
