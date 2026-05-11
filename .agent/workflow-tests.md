# Workflow: Testing
- **Unit Tests**: Use NUnit for parser logic (no DB needed).
- **Integration**: Use `Testcontainers` for MSSQL and Postgres.
- **Naming**: `MethodName_StateUnderTest_ExpectedBehavior`.
- **Data**: Store test YAMLs in `tests/Yami.IntegrationTests/Resources`.
