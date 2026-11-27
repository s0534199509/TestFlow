# 01-update-ef-core-packages: Align EF Core package versions

## Research Findings

- **Project**: `TestFlow/TestFlow.csproj`, SDK-style console application targeting `net10.0`.
- **Package management**: Standard direct `PackageReference`; `get_project_dependencies` found no Central Package Management file or imported package definitions.
- **Current resolved versions**: `EFCore.NamingConventions` resolves to `10.0.0-rc.1` because the requested `10.0.0-expressive.2` package is unavailable; all four Microsoft EF Core references resolve to `10.0.1`.
- **Selected stable versions**: `EFCore.NamingConventions` `10.0.1`; `Microsoft.EntityFrameworkCore`, `Design`, `SqlServer`, and `Tools` `10.0.15`. Tools remains on EF Core 10 rather than the independently recommended 11.0.0 so the runtime/provider/design/tooling family stays on one major version.
- **Breaking-change reference**: `apidiff/Microsoft.EntityFrameworkCore.apidiff.md` reports removal of an internal `ArrayPropertyValues` constructor. No project source references that internal type, so no source edit is expected.
- **Affected source**: `TestFlow/TestFlowContect.cs` uses `DbContext` and `UseSqlServer`; no migration source or public usage of the removed internal API was found.

## Execution

Update the five direct package references, restore, and build the project. Preserve application source and existing database initialization behavior.

**Done when**: All five requested package references are at the selected stable versions, restore succeeds without the prior prerelease resolution, the project builds without errors or warnings, and the existing DbContext source remains compatible.
