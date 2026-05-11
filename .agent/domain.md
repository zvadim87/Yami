# Domain: YAML & SQL Mapping
- **YAML Schema**:
  - `up/down` blocks are mandatory.
  - Commands: `table`, `sql`, `dropTable`, `index`.
- **Type Mapping**:
  - `string` -> `nvarchar(max)` (MSSQL) / `text` (PG).
  - `uuid` -> `uniqueidentifier` (MSSQL) / `uuid` (PG).
- **Transactions**: Every migration must run within a single DB transaction.
