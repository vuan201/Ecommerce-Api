---
description: Create an EF Core migration for the current DB provider
argument-hint: MigrationName (e.g., AddWishlistTable)
---

Create EF Core migration "$ARGUMENTS".

## Steps

1. Read `Api/appsettings.json` to find `DatabaseProvider` value
2. Read the connection string for that provider
3. Set environment variables:
   ```powershell
   $env:DB_PROVIDER="SqlServer"   # or PostgreSQL or Sqlite
   $env:DB_CONNECTION="..."
   ```
4. Show the migration command to user and ask for confirmation BEFORE running:
   ```powershell
   dotnet ef migrations add $ARGUMENTS `
     --project src/ECommerce.Infrastructure `
     --startup-project Api `
     --output-dir Persistence/Migrations/SqlServer
   ```
5. After confirmation, run migration
6. Verify the migration file was created in correct folder
7. Ask user if they want to apply: `dotnet ef database update`

## Rules
- NEVER run `database update` without explicit user confirmation
- Migration name must be descriptive (NOT "Migration1", "Update", etc.)
- Check for pending model changes before creating migration
