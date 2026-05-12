# Формат миграций

Миграции описываются в YAML-файлах с двумя основными секциями: `up` (применение) и `down` (откат).

## Структура файла

```yaml
version: 1
name: "описание миграции"
up:
  - <операция>
down:
  - <операция>
```

## Операции

### create_table

```yaml
- create_table: users
  columns:
    id: int primary key autoincrement
    name: text not null
    email: text unique
  options:
    without_rowid: true
```

### add_column

```yaml
- add_column: users
  columns:
    age: int default 0
```

### drop_table

```yaml
- drop_table: users
```

### create_index

```yaml
- create_index: idx_users_email
  on: users
  columns: [email]
  unique: true
```

### execute_sql

```yaml
- execute_sql: "UPDATE users SET status = 'active' WHERE status IS NULL"
```

## Типы данных

| Yami      | SQLite       | PostgreSQL  |
|-----------|-------------|-------------|
| int       | INTEGER     | INTEGER     |
| text      | TEXT        | TEXT        |
| bool      | INTEGER     | BOOLEAN     |
| datetime  | TEXT        | TIMESTAMP   |
| float     | REAL        | DOUBLE PRECISION |
| blob      | BLOB        | BYTEA       |
