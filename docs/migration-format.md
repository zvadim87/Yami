# Формат миграций

Миграции описываются в YAML-файлах с двумя основными секциями: `up` (применение) и `down` (откат).

## Структура файла

```yaml
version: 1
description: "Краткое описание миграции"
author: "Автор миграции"
up:
  - <операция>
down:
  - <операция>
```

## Таблицы

### add_table

```yaml
- add_table:
    name: users
    columns:
      - name: id
        type: int
        pkey: true
        identity: true
        nullable: false
      - name: email
        type: varchar(255)
        unique: true
      - name: department_id
        type: int
        index: ix_users_department_id
        ref_to: departments(id)
        on_delete: cascade
    indexes:
      - name: idx_users_email
        columns: email desc
        unique: true
      - name: idx_users_email
        columns: email asc
    fkeys:
      - name: ix_users_department_id
        columns: [department_id]
        ref:
          table: departments
          columns: [id]
    primary_key: [id]
```

### drop_table

```yaml
- drop_table:
    names: [ users ]
```

### alter_table

```yaml
- alter_table:
    name: users
    rename_to: accounts
```

## Колонки

### add_column

```yaml
- add_column:
    table: users
    columns:
      - name: age
        type: int
        default: 0
        not_null: true
```

### drop_column

```yaml
- drop_column:
    table: users
    columns: [age]
```

### alter_column

```yaml
- alter_column:
    table: users
    column: email
    type: varchar(300)
    not_null: true
    
```

## Индексы

### add_index

```yaml
- add_index:
    name: idx_users_email
    table: users
    columns: [email]
    unique: true
```

### drop_index

```yaml
- drop_index:
    name: idx_users_email
    table: users
```

## Первичные ключи

### add_pkey

```yaml
- add_pkey:
    table: users
    columns: [id]
```

### drop_pkey

```yaml
- drop_pkey:
    table: users
```

## Внешние ключи

### add_fkey — полная форма

```yaml
- add_fkey:
    name: fk_orders_user_id
    table: orders
    columns: [user_id]
    ref:
      table: users
      columns: [id]
    on_delete: cascade
    on_update: restrict
```

### add_fkey — краткая форма (from / to)

```yaml
- add_fkey:
    name: fk_orders_user_id
    from: orders(user_id)
    to: users(id)
    on_delete: cascade
```

Для композитных ключей:

```yaml
- add_fkey:
    name: fk_orders_user_dept
    from: orders(user_id, dept_id)
    to: departments(id, dept_id)
```

### drop_fkey

```yaml
- drop_fkey:
    table: orders
    name: fk_orders_user_id
```

## Unique-ограничения

### add_unique

```yaml
- add_unique:
    name: uq_users_email
    table: users
    columns: [email]
```

### drop_unique

```yaml
- drop_unique:
    table: users
    name: uq_users_email
```

## Check-ограничения

### add_check

```yaml
- add_check:
    name: ck_products_price
    table: products
    expression: "price > 0"
```

### drop_check

```yaml
- drop_check:
    table: products
    name: ck_products_price
```

## Выполнение SQL

### execute_sql

```yaml
- execute_sql:
    sql: "UPDATE users SET status = 'active' WHERE status IS NULL"
```

## Inline-декларации

При создании таблицы через `add_table` можно задавать индексы, ключи и ограничения прямо на месте, без отдельных операций.

### Атрибуты колонок

| Атрибут | Описание | Пример |
|---------|----------|--------|
| `primary_key` | Включает колонку в первичный ключ | `true` |
| `autoincrement` | Автоинкремент (true или {start, increment}) | `true`, `{start: 100, increment: 5}` |
| `nullable` | Разрешён ли NULL | `false` |
| `default` | Значение по умолчанию | `0`, `'active'` |
| `unique` | Unique-ограничение на колонку | `true` |
| `ref` | Внешний ключ на уровне колонки (строка `table(column)`) | `departments(id)` |
| `on_delete` | Поведение при удалении (cascade, set_null, restrict, no_action) | `cascade` |
| `on_update` | Поведение при обновлении | `restrict` |

```yaml
- add_table:
    name: orders
    columns:
      - name: id
        type: int
        primary_key: true
        autoincrement: { start: 1000, increment: 1 }
      - name: user_id
        type: int
        ref: users(id)
        on_delete: cascade
      - name: email
        type: varchar(255)
        unique: true
```

### Секции в add_table

| Секция | Описание |
|--------|----------|
| `primary_key` | Составной первичный ключ (массив имён колонок) |
| `indexes` | Список индексов |
| `foreign_keys` | Список внешних ключей (полная форма) |

```yaml
- add_table:
    name: order_items
    columns:
      - name: order_id
        type: int
      - name: product_id
        type: int
      - name: quantity
        type: int
    primary_key: [order_id, product_id]
    indexes:
      - name: idx_order_items_product
        columns: [product_id]
    foreign_keys:
      - name: fk_order_items_order
        columns: [order_id]
        ref:
          table: orders
          columns: [id]
      - name: fk_order_items_product
        columns: [product_id]
        ref:
          table: products
          columns: [id]
```

## Типы данных

| Yami | SQL Server | PostgreSQL |
|------|-----------|------------|
| `int` | `INT` | `INTEGER` |
| `bigint` | `BIGINT` | `BIGINT` |
| `smallint` | `SMALLINT` | `SMALLINT` |
| `text` | `NVARCHAR(MAX)` | `TEXT` |
| `varchar(N)` | `NVARCHAR(N)` / `VARCHAR(N)` | `VARCHAR(N)` |
| `bool` | `BIT` | `BOOLEAN` |
| `datetime` | `DATETIME2` | `TIMESTAMP` |
| `date` | `DATE` | `DATE` |
| `float` | `FLOAT` | `DOUBLE PRECISION` |
| `decimal(p,s)` | `DECIMAL(p,s)` | `DECIMAL(p,s)` |
| `blob` | `VARBINARY(MAX)` | `BYTEA` |
| `uuid` | `UNIQUEIDENTIFIER` | `UUID` |
| `json` | `NVARCHAR(MAX)` | `JSONB` |
