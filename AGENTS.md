# Правила проєкту AI Experts

## Стек і структура

- C#, .NET 10 (`net10.0`), ASP.NET Core 10, EF Core 10, Microsoft SQL Server.
- Рішення `AIExperts.sln` у корені. `AIExperts.Web/AIExperts.Web.csproj` — єдиний вебзастосунок і точка реєстрації залежностей.
- Кожен із чотирьох погоджених контекстів має окремий .NET-проєкт у `BC/`. Назви, словник, події та внутрішня структура визначені в [docs/bc-map.md](docs/bc-map.md). Створюйте теки лише за потреби контексту.
- HTTP-контролери та MCP-інструменти делегують бізнес-логіку сервісам. Міжконтекстну взаємодію будуйте за подіями з карти. Для потрібного іншому контексту сервісу використовуйте інтерфейс із `Interfaces/Services/` контексту-власника та реєстрацію через DI. Залежності між проєктами мають бути ациклічними.

## Дані й конвенції

- Для кожного контексту, якому потрібне зберігання, передбачайте власні `DbContext`, схему SQL Server і міграції. Реалізації зберігання, конфігурації мапінгу EF та міграції розміщуйте в `Repositories/`, `Repositories/Configurations/` і `Repositories/Migrations/` відповідного контексту.
- Для нових внутрішніх сутностей використовуйте `Guid.NewGuid()`. Зовнішні ID зберігайте у форматі джерела.
- Для HTTP-помилок використовуйте `ProblemDetails`. Форматування та базовий стиль визначає кореневий `.editorconfig`.
- Модульні, інтеграційні й архітектурні тести пишіть на MSTest. Тест запуску через `WebApplicationFactory` перевіряє старт вебзастосунку та успішну відповідь `GET /health`. Архітектурні тести перевіряють дозволені залежності між контекстами. У каркасі список прямих посилань між проєктами `BC/` порожній.
- GitHub Actions запускає збірку, тести та перевірку форматування.

## Команди після створення каркаса

Запускайте з кореня репозиторію.

```powershell
dotnet build AIExperts.sln
dotnet run --project AIExperts.Web/AIExperts.Web.csproj
dotnet test AIExperts.sln
dotnet format AIExperts.sln --verify-no-changes
```

## Міграції

Відновлюйте локальний `dotnet-ef` версії 10 із `.config/dotnet-tools.json`. Початкову перевірку EF виконуйте на тестовій базі SQL Server зі схемою `StageConfiguration`. Перед запуском задайте рядок підключення `ConnectionStrings__StageConfiguration` для цієї бази.

```powershell
dotnet tool restore
dotnet ef migrations add InitialStageConfiguration --project BC/StageConfiguration/StageConfiguration.csproj --startup-project AIExperts.Web/AIExperts.Web.csproj --context StageConfigurationDbContext --output-dir Repositories/Migrations
dotnet ef database update --project BC/StageConfiguration/StageConfiguration.csproj --startup-project AIExperts.Web/AIExperts.Web.csproj --context StageConfigurationDbContext
dotnet ef database update 0 --project BC/StageConfiguration/StageConfiguration.csproj --startup-project AIExperts.Web/AIExperts.Web.csproj --context StageConfigurationDbContext
```

Команда `migrations add` створює початкову міграцію один раз. Для вже доданої міграції команди `database update` перевіряють застосування та відкат. Для інших контекстів зі зберіганням вказуйте їхній проєкт і `DbContext`, зберігаючи `AIExperts.Web` як стартовий проєкт.
