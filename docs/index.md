# Yami — YAML Migrations

Библиотека для выполнения миграций БД на основе yaml-файлов.

## Содержание

- [Начало работы](getting-started.md)
- [Формат миграций](migration-format.md)
- [API](api.md)

## Описание

Yami позволяет описывать миграции базы данных в декларативном YAML-формате, без написания SQL-скриптов вручную.

Поддерживаемые СУБД:

- PostgreSQL
- SQL Server

## Установка

NuGet-пакет:
```
dotnet add package Yami
```

## Быстрый старт

```yaml
# example.yaml
up:
  - create_table: users
    columns:
      id: int primary key
      name: text not null
      email: text unique

down:
  - drop_table: users
```
