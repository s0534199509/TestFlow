# NuGet Package Upgrade

## Strategy
Upgrade the scoped EF Core packages to stable versions supported by net10.0, keeping the package family aligned and avoiding preview releases.

## Preferences
- **Flow Mode**: Automatic
- **Commit Strategy**: After Each Task
- **Pace**: Standard
- **Scope**: TestFlow/TestFlow.csproj
- **Packages**: EFCore.NamingConventions and Microsoft.EntityFrameworkCore.* packages
- **Version Policy**: Newest stable versions compatible with net10.0
- **API Scan**: Quick assessment by default
- **Selected Versions**: EFCore.NamingConventions 10.0.1; Microsoft.EntityFrameworkCore, Design, SqlServer, and Tools 10.0.15
- **Package Management**: Direct PackageReference entries in TestFlow/TestFlow.csproj; no Directory.Packages.props detected
- **Code Language**: Keep all code comments and exception messages in English

## Decisions
- No Git repository was detected in the workspace, so no branch or commit operations will be performed.
- Keep Microsoft.EntityFrameworkCore.Tools on the EF Core 10.0.15 line instead of the independently recommended 11.0.0, to avoid mixing EF Core major versions with the net10.0 runtime/design/provider packages.
- Accept the internal ArrayPropertyValues constructor API diff because the project does not reference the internal type and the quick usage scan found no matches.
