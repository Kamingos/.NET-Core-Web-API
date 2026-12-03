# .NET-Core-Web-API
проект по серии уроков на ютубе (изменения от себя описаны ниже)

# Ссылка: https://www.youtube.com/watch?v=Q4LB-Ju2Mz8&list=PLEtg-LdqEKXbpq4RtUp1hxZ6ByGjnvQs4&index=1

# Стек:
- Чистая архитектура;
- ASP .NET Core;
- Kestrel;
- EF Core;
- Swagger;
- IdentityServer4;
- C#;
- SQLite — Решил заменить на PostgreSQL;
- Fluent Validation;
- XUnit;
- NSwag Studio;
- Serilog;
- Automapper; — решил отказаться, потому что сейчас технология считается неактуальной. DTO объекты будут реализовываться методами расширения
- MediatR;
- CQRS;

# Изменения от себя
- Используются новые версии .NET и других библиотек (.NET 10)
- Для передачи данных используются record типы, т.к они хорошо для этого подходят
- Маперы заменены на методы расширения
- Добавлен Dockeр, проект можно запустить через docker compose
- В git используется только ветка main, git flow в этом проекте нету
