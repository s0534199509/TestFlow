# NuGet Package Upgrade Plan

## Overview

**Target**: Align EF Core and EFCore.NamingConventions packages with stable versions compatible with net10.0 and remove the current prerelease package resolution.
**Scope**: One small console project, `TestFlow/TestFlow.csproj`, using SQL Server LocalDB and an EF Core DbContext.

## Tasks

### 01-update-ef-core-packages: Align EF Core package versions

Update the project package references to stable, compatible versions: `Microsoft.EntityFrameworkCore`, `Design`, `SqlServer`, and `Tools` to `10.0.15`, and `EFCore.NamingConventions` to `10.0.1`. Keep the EF Core package family on the same major/minor line rather than mixing EF Core 10 runtime/design packages with Tools 11.0.0. The package references are direct project references; no central package management file is present.

The assessment API diff for `Microsoft.EntityFrameworkCore` reports one removed constructor on the internal `ArrayPropertyValues` type. The quick scan found no heuristic usage, and the project source does not reference this internal type, so accept this finding without a code migration. Verify restore, vulnerability output, and compilation after the update.

**Done when**: All five requested package references are at the selected stable versions, restore succeeds without the prior prerelease resolution, the project builds without errors or warnings, and the existing DbContext source remains compatible.

---

### 02-validate-ef-core-project: Validate EF Core configuration and package health

Validate the upgraded project and its EF Core design-time dependencies. Confirm that the DbContext, SQL Server provider, and existing migration-related tooling still resolve correctly, and inspect package vulnerability output after restore. Do not change destructive database initialization behavior as part of this package-only upgrade.

**Done when**: `dotnet restore`, `dotnet build`, and package vulnerability checks complete successfully; no EF Core major-version mismatch remains; and no source changes are required for the assessed API diff.
