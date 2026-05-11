---
description: Review a feature for architecture violations, naming conventions, and design compliance
argument-hint: FeatureName (e.g., Products, Orders)
---

Review the feature "$ARGUMENTS" for code quality and convention compliance.

## What to check

### 1. Architecture violations
- Does any file import from a layer it shouldn't?
- Does the handler contain any Infrastructure-specific code?

### 2. Naming conventions (rules/naming-conventions.md)
- Command/Query names correct?
- DTO names follow *Request (input) / *Dto (output) pattern?
- Handler class name matches command/query?

### 3. Design decisions (rules/design-decisions.md)
- No `decimal` used directly for money — must use `Money` value object
- No hard delete — uses `_uow.Xxx.Remove()` (soft delete via interceptor)
- Cart operations go through `ICartRepository`, not `IUnitOfWork`
- Controllers return `ApiResponse<T>` wrapper, not raw data
- Entities not returned directly from controllers

### 4. Security
- Is authorization attribute correctly applied?
- Is current user validated (users can only access their own data)?

### 5. Missing pieces
- Is there a FluentValidation validator for commands?
- Is AutoMapper profile registered?
- Are async/await and CancellationToken used throughout?

## Output format
List issues grouped by: Critical | Warning | Info
