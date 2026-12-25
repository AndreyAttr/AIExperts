---
status: current
mode: greenfield-bootstrap
updated_at: "2026-12-25"
reflects_commit: "9aa8db9"
---

# Карта архітектури AI Experts

Карта описує цільову основу каркаса. AI Experts координує розмови людей із кількома AI-експертами в межах налаштованої сцени. Перший прототип працює з текстовим Telegram-чатом. [README.md](../README.md#як-працює-система)

## Стек

C# і .NET 10, ASP.NET Core 10, EF Core 10 та Microsoft SQL Server. Кореневе рішення `AIExperts.sln` об’єднує `AIExperts.Web` і окремий .NET-проєкт для кожного контексту. Команди збірки, запуску, тестів, форматування та міграцій визначені в [AGENTS.md](../AGENTS.md).

## C4 — цільова система

```mermaid
C4Context
    title Контекст AI Experts
    Person(participant, "Учасник розмови", "Спілкується з AI-експертами або спостерігає за їхньою дискусією")
    System(ai_experts, "AI Experts", "Координує розмову в межах налаштованої сцени")
    System_Ext(messenger, "External Messenger", "Telegram для текстового прототипу")
    System_Ext(ai_client, "External AI Client", "AI-клієнт користувача, спосіб підключення потребує PoC")
    Rel(participant, messenger, "Читає та надсилає повідомлення")
    Rel(messenger, ai_experts, "Передає вхідні повідомлення")
    Rel(ai_experts, messenger, "Публікує відповіді експертів")
    Rel(ai_experts, ai_client, "Передає завдання")
    Rel(ai_client, ai_experts, "Повертає відповіді та стан підключення")
```

```mermaid
C4Container
    title Контейнери AI Experts
    System_Ext(messenger, "External Messenger", "Telegram для текстового прототипу")
    System_Ext(ai_client, "External AI Client", "Спосіб підключення потребує PoC")
    System_Boundary(ai_experts, "AI Experts") {
        Container(web, "AIExperts.Web", "ASP.NET Core 10", "Єдиний вебзастосунок із чотирма контекстами")
        ContainerDb(database, "База AI Experts", "Microsoft SQL Server", "Окремі схеми контекстів зі зберіганням")
    }
    Rel(messenger, web, "Передає повідомлення через Conversations")
    Rel(web, messenger, "Публікує відповіді через Conversations")
    Rel(web, ai_client, "Передає завдання через Experts Communication")
    Rel(ai_client, web, "Повертає відповіді та стан підключення")
    Rel(web, database, "Читає та записує через DbContext контексту-власника", "EF Core 10")
```

## Контексти і словник

Події та терміни наведені за [картою контекстів](bc-map.md#карта-взаємодії-контекстів) (`docs/bc-map.md:6`).

| Контекст і каталог | Відповідальність | Терміни |
| --- | --- | --- |
| Stage Configuration · `BC/StageConfiguration/` | Налаштування сцени, команд та експертів | `Stage`, `Team`, `Expert`, `Role`, `Profile` |
| Orchestration · `BC/Orchestration/` | Керування сесіями, контекстом і порядком відповідей | `SessionManager`, `Session`, `Participant`, `ConversationContext`, `ExpertRequest` |
| Experts Communication · `BC/ExpertsCommunication/` | Взаємодія з AI-клієнтами експертів | `ExpertConnection`, `ExpertClient`, `ExpertRequest`, `ExpertReply` |
| Conversations · `BC/Conversations/` | Повідомлення та публікація відповідей у зовнішніх чатах | `Conversation`, `ChannelAdapter`, `Message`, `Author` |

| Контекст | Вхідні події | Вихідні події |
| --- | --- | --- |
| Stage Configuration | — | `StageConfigured` |
| Orchestration | `StageConfigured`, `MessageReceived`, `ExpertConnected`, `ExpertDisconnected`, `ExpertReplyReceived`, `ExpertRequestFailed`, `ExpertReplyPublished`, `ExpertReplyPublicationFailed` | `SessionStarted`, `ExpertReplyRequested`, `ExpertReplyApproved`, `SessionEnded` |
| Experts Communication | `SessionStarted`, `ExpertReplyRequested`, `SessionEnded` | `ExpertConnected`, `ExpertDisconnected`, `ExpertReplyReceived`, `ExpertRequestFailed` |
| Conversations | `ExpertReplyApproved` | `MessageReceived`, `ExpertReplyPublished`, `ExpertReplyPublicationFailed` |

Черга відповідей належить Orchestration. Експерти можуть готувати відповіді паралельно. Система публікує їх у порядку, визначеному оркестратором. Підготовку вже розпочатої відповіді продовжують після надходження нового людського повідомлення. [docs/bc-map.md](bc-map.md#карта-взаємодії-контекстів), [README.md](../README.md#як-працює-система)

## Будова контекстів

Спільний шаблон із [docs/bc-map.md](bc-map.md#будова-контекстів) (`docs/bc-map.md:48`, `docs/bc-map.md:60`, `docs/bc-map.md:92`).

| Розташування в контексті | Призначення |
| --- | --- |
| `README.md` | Призначення контексту, терміни й події |
| `<Context>Registration.cs` | Реєстрація сервісів і адаптерів через DI з `AIExperts.Web` |
| `Interfaces/Services/`, `Interfaces/Repositories/`, `Interfaces/Integrations/` | Контракти сервісів за потреби, репозиторіїв та `IUnitOfWork`, зовнішніх інтеграцій |
| `Services/` | Бізнес-сценарії, які використовують інтерфейси залежностей |
| `Repositories/`, `Repositories/Configurations/`, `Repositories/Migrations/` | Реалізації зберігання, `IUnitOfWork` і `DbContext`, мапінг EF та міграції |
| `Integrations/` | Адаптери зовнішніх систем |
| `Models/`, `Dto/` | Доменні моделі та DTO для обміну між контекстами |
| `Http/Controllers/`, `Http/Requests/`, `Http/Responses/` | Контролери та DTO HTTP-запитів і відповідей |

Створюємо теки за потребою контексту. Орієнтири для нових адаптерів — `BC/ExpertsCommunication/Integrations/McpAdapter/Tools/` для MCP-інструментів та `BC/Conversations/Integrations/TelegramAdapter/` для Telegram. Контролери й MCP-інструменти викликають бізнес-сервіси. Якщо сервіс потрібен іншому контексту, його контракт належить `Interfaces/Services/` контексту-власника. [docs/bc-map.md](bc-map.md#будова-контекстів)

## Сховище і конвенції

- **Дані.** Кожен контекст зі зберіганням має власний `DbContext`, схему й міграції. У каркасі `StageConfigurationDbContext` і схема `StageConfiguration` слугують для перевірки міграції. Локальний `dotnet-ef` запускається з `AIExperts.Web` як стартовим проєктом. [AGENTS.md](../AGENTS.md#міграції)
- **Ідентифікатори.** Нові внутрішні сутності отримують `Guid.NewGuid()`. Зовнішні ID зберігаються у форматі джерела. [AGENTS.md](../AGENTS.md#дані-й-конвенції)
- **HTTP-помилки та стиль.** `ProblemDetails` для HTTP-помилок, `.editorconfig` для стилю. [AGENTS.md](../AGENTS.md#дані-й-конвенції)
- **Перевірки.** MSTest для модульних та інтеграційних тестів. `WebApplicationFactory` перевіряє запуск і відповідь `GET /health`. Архітектурні тести перевіряють дозволені залежності між контекстами. GitHub Actions перевіряє збірку, тести й форматування. [AGENTS.md](../AGENTS.md#дані-й-конвенції)

## Межі першого прототипу

Інтерфейс взаємодії з учасниками — текстовий чат Telegram. Zoom, Slack і голосова взаємодія належать до подальших розширень. Перший прототип використовує підготовлені профілі експертів. Механізм підключення до AI-клієнтів визначить PoC. [README.md](../README.md), [docs/bc-map.md](bc-map.md#карта-взаємодії-контекстів)

## Архітектурні рішення

- [ADR 0001 — стек і вебзастосунок](adr/0001-stack.md)
- [ADR 0002 — межі та будова контекстів](adr/0002-bounded-contexts.md)
- [ADR 0003 — зберігання та міграції](adr/0003-persistence.md)
