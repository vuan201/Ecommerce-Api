---
description: Add a new Domain entity with full EF Core and Repository wiring
argument-hint: EntityName (e.g., Wishlist, Tag)
---

Add a new entity called "$ARGUMENTS" to the ECommerce API.

## Steps in order

### 1. Domain/Entities/
Create `src/ECommerce.Domain/Entities/{Folder}/$ARGUMENTS.cs`
- Inherit `AuditableEntity` (if needs soft delete + timestamps) or `BaseEntity`
- Private setters, static `Create()` factory method
- Business methods that enforce invariants

### 2. Domain/Interfaces/Repositories/
Create `src/ECommerce.Domain/Interfaces/Repositories/I$ARGUMENTSRepository.cs`
- Extend `IRepository<$ARGUMENTS>` if standard CRUD
- Add specialized methods (GetBySlug, GetByUser, etc.)

### 3. Infrastructure/Persistence/Configurations/
Create `src/ECommerce.Infrastructure/Persistence/Configurations/$ARGUMENTSConfiguration.cs`
- Implement `IEntityTypeConfiguration<$ARGUMENTS>`
- Add `builder.HasQueryFilter(e => !e.IsDeleted)` if AuditableEntity
- Map Money value objects with `OwnsOne()`
- Set max lengths, required, indexes, unique constraints

### 4. Infrastructure/Persistence/ApplicationDbContext.cs
Add: `public DbSet<$ARGUMENTS> $ARGUMENTSs => Set<$ARGUMENTS>();`

### 5. Infrastructure/Persistence/Repositories/
Create `$ARGUMENTSRepository.cs` implementing the interface

### 6. Infrastructure/Persistence/UnitOfWork.cs
Add property: `public I$ARGUMENTSRepository $ARGUMENTSs { get; }`

### 7. Domain/Interfaces/Repositories/IUnitOfWork.cs
Add property: `I$ARGUMENTSRepository $ARGUMENTSs { get; }`

### 8. Remind user to run migration
Suggest: `/run-migration Add$ARGUMENTSTable`

## Rules
- ALWAYS use private setters in entity
- ALWAYS add HasQueryFilter for AuditableEntity
- NEVER add logic in configuration files — only EF mapping
