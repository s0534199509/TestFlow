# 02-validate-ef-core-project: Validate EF Core configuration and package health

Validate the upgraded project and its EF Core design-time dependencies. Confirm that the DbContext, SQL Server provider, and existing migration-related tooling still resolve correctly, and inspect package vulnerability output after restore. Do not change destructive database initialization behavior as part of this package-only upgrade.

**Done when**: `dotnet restore`, `dotnet build`, and package vulnerability checks complete successfully; no EF Core major-version mismatch remains; and no source changes are required for the assessed API diff.
