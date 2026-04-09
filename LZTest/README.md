# Проєкт LZTest

Це застосунок на базі ASP.NET Core 9.0, що демонструє багатошарову архітектуру з використанням MVC для веб-інтерфейсу та Web API для взаємодії з даними. Він керує статтями та продуктами, інтегруючись із зовнішнім API (FakeStoreAPI) та базою даних PostgreSQL.

## 🚀 Особливості

- **Керування статтями**: Створення, читання, оновлення та видалення статей із підтримкою тегів.
- **Каталог товарів**: Перегляд товарів, отриманих із зовнішнього [FakeStoreAPI](https://fakestoreapi.com/).
- **Web API та UI**: Підхід із подвійним інтерфейсом за допомогою MVC-контролерів та Web API контролерів.
- **Збереження даних**: Використовує Entity Framework Core з PostgreSQL.
- **Інтеграція OpenAPI**: Інтегрована документація API за допомогою Swagger/OpenAPI.

## 🛠️ Стек технологій

- **Фреймворк**: .NET 9.0 (ASP.NET Core)
- **База даних**: PostgreSQL
- **ORM**: Entity Framework Core
- **Документація API**: Microsoft.AspNetCore.OpenApi
- **UI**: MVC Razor Views з Bootstrap та jQuery
- **Зовнішня інтеграція**: FakeStoreAPI через `HttpClient`

## 📂 Структура проєкту

Проєкт дотримується багатошарової архітектури для розділення відповідальностей:

- **LZTest (Root)**: Основний веб-проєкт, що містить контролери (MVC та WebAPI), представлення (Views) та конфігурацію.
- **Domain**: Містить основну бізнес-логіку, сутності (`Domain.Entries`), перерахування (enums) та інтерфейси репозиторіїв.
- **Application**: Містить сервіси бізнес-логіки, інтерфейси, моделі (DTO) та фабрики.
- **Infrastructure**: Обробляє зовнішні питання, такі як контекст бази даних (`ApplicationDbContext`), реалізації репозиторіїв та інтеграцію із зовнішніми сервісами (FakeStoreService).

## ⚙️ Початок роботи

### Попередні вимоги

- [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- Екземпляр бази даних [PostgreSQL](https://www.postgresql.org/download/)

### Налаштування бази даних

1.  Оновіть рядок підключення у файлі `appsettings.Development.json`, вказавши ваш екземпляр PostgreSQL:
    ```json
    "ConnectionStrings": {
      "DefaultConnection": "..."
    }
    ```
2.  Застосуйте міграції для створення схеми бази даних:
    ```bash
    dotnet ef database update
    ```

### Запуск застосунку

1.  Клонуйте репозиторій та перейдіть до каталогу проєкту.
2.  Запустіть застосунок:
    ```bash
    dotnet run
    ```
3.  Застосунок буде доступний за адресою `https://localhost:5182` (`https://localhost:7289`).

## 📖 Документація API

При запуску в режимі **Development** ви можете отримати доступ до визначення OpenAPI:
- OpenAPI JSON: `https://localhost:5182/openapi/v1.json` або `https://localhost:7289/openapi/v1.json`

## 📝 Ліцензія

Цей проєкт призначений для демонстраційних цілей.
