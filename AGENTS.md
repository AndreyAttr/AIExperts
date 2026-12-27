# Правила проєкту AI Experts

## Стек і структура

- C#, .NET 10 (`net10.0`), ASP.NET Core 10, EF Core 10, Microsoft SQL Server.
- Рішення `AIExperts.sln` у корені. `AIExperts.Web/AIExperts.Web.csproj` — єдиний вебзастосунок і точка реєстрації залежностей.
- Кожен із чотирьох погоджених контекстів має окремий .NET-проєкт у `BC/`. Назви, словник, події та внутрішня структура визначені в [docs/bc-map.md](docs/bc-map.md). Створюйте теки лише за потреби контексту.
- HTTP-контролери та MCP-інструменти делегують бізнес-логіку сервісам. Міжконтекстну взаємодію будуйте за подіями з карти. Для потрібного іншому контексту сервісу використовуйте інтерфейс із `Interfaces/Services/` контексту-власника та реєстрацію через DI. Залежності між проєктами мають бути ациклічними.

## Architecture

Перед роботою з кодом обов’язково прочитай ARCHITECTURE.md

@ARCHITECTURE.md

- `AIExperts.Web` може імпортувати точки реєстрації контекстів. Контексти не імпортують вебзастосунок або тести.
- Усередині контексту HTTP- та інтеграційні адаптери викликають сервіси. Моделі й бізнес-сервіси не імпортують реалізації з `Http/`, `Integrations/` і `Repositories/`. Реалізації адаптерів і зберігання залежать від портів свого контексту.
- У каркасі прямі залежності між проєктами в `BC/` заборонені. Після погодження прямої залежності можна імпортувати лише відповідний публічний контракт із `Dto/` або `Interfaces/Services/` контексту-власника. Імпортувати чужі моделі, реалізації сервісів, репозиторії, `DbContext`, міграції та адаптери заборонено. Залежності мають бути ациклічними.

## Документація

- [README.md](README.md) — ідея та обсяг прототипу.
- [SPEC.md](SPEC.md) — цілі й критерії приймання першої версії.
- [ARCHITECTURE.md](ARCHITECTURE.md) — стислий опис шарів і залежностей.
- [docs/architecture-map.md](docs/architecture-map.md) — повна карта архітектури та C4-діаграми.
- [docs/bc-map.md](docs/bc-map.md) — межі, словник, події й структура контекстів. Локальний `README.md` є в кожному проєкті `BC/`.
- [docs/adr/](docs/adr/) — збережені архітектурні рішення.
- [docs/features/_scaffold/tasks/tasks.json](docs/features/_scaffold/tasks/tasks.json) — план каркаса та критерії готовності.

## Дані й конвенції

- Для кожного контексту, якому потрібне зберігання, передбачайте власні `DbContext`, схему SQL Server і міграції. Реалізації зберігання, конфігурації мапінгу EF та міграції розміщуйте в `Repositories/`, `Repositories/Configurations/` і `Repositories/Migrations/` відповідного контексту.
- Для нових внутрішніх сутностей використовуйте `new Guid()`. Зовнішні ID зберігайте у форматі джерела.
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
dotnet test AIExperts.sln --filter FullyQualifiedName~ArchitectureTests
```

GNU Make на Windows запускає ті самі команди. `make run` запускає вебзастосунок. `make build`, `make test` і `make format` виконують збірку, тести й перевірку формату. `make lint` перевіряє форматування, потім запускає лише архітектурний тест залежностей.

## Міграції

Відновлюйте локальний `dotnet-ef` версії 10 із `.config/dotnet-tools.json`. Перед перевіркою задайте змінну середовища `ConnectionStrings__StageConfiguration` з підключенням до тестової SQL Server. Початкова міграція створює схему `StageConfiguration` у базі, де такої схеми ще немає. Відкат до `0` видаляє схему та залишає порожню службову таблицю журналу EF.

```powershell
dotnet tool restore
dotnet ef migrations add InitialStageConfiguration --project BC/StageConfiguration/StageConfiguration.csproj --startup-project AIExperts.Web/AIExperts.Web.csproj --context StageConfigurationDbContext --output-dir Repositories/Migrations
dotnet ef database update --project BC/StageConfiguration/StageConfiguration.csproj --startup-project AIExperts.Web/AIExperts.Web.csproj --context StageConfigurationDbContext
dotnet ef database update 0 --project BC/StageConfiguration/StageConfiguration.csproj --startup-project AIExperts.Web/AIExperts.Web.csproj --context StageConfigurationDbContext
```

Команда `migrations add` створює початкову міграцію один раз. Для вже доданої міграції команди `database update` перевіряють застосування та відкат. Для інших контекстів зі зберіганням вказуйте їхній проєкт і `DbContext`, зберігаючи `AIExperts.Web` як стартовий проєкт.
