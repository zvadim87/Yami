# Identity & Coding Standards
- **Language**: C# 12 features (where compatible), target .NET Standard 2.0.
- **Naming**: PascalCase for members, camelCase for locals, `I` prefix for interfaces.
- **Async**: Always use `CancellationToken` and `.ConfigureAwait(false)`.
- **Patterns**: Use Strategy (for DB providers) and Factory patterns.
- **Safety**: No `null` allowed where `Nullable` is enabled. Use Guard clauses.
- **NuGet**: No new dependencies without explicit permission.
