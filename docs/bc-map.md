# Bounded Context Map

## Карта взаємодії контекстів


| BC | Events | Terms |
| --- | --- | --- |
| **Stage Configuration** | **Out:** `StageConfigured` | `Stage`, `Team`, `Expert`, `Role`, `Profile` |
| **Orchestration** | **In:** `StageConfigured`, `MessageReceived`, `ExpertConnected`, `ExpertDisconnected`, `ExpertReplyReceived`, `ExpertRequestFailed`, `ExpertReplyPublished`, `ExpertReplyPublicationFailed`; **Out:** `SessionStarted`, `ExpertReplyRequested`, `ExpertReplyApproved`, `SessionEnded` | `SessionManager`, `Session`, `Participant`, `ConversationContext`, `ExpertRequest` |
| **Experts Communication** | **In:** `SessionStarted`, `ExpertReplyRequested`, `SessionEnded`; **Out:** `ExpertConnected`, `ExpertDisconnected`, `ExpertReplyReceived`, `ExpertRequestFailed` | `ExpertConnection`, `ExpertClient`, `ExpertRequest`, `ExpertReply` |
| **Conversations** | **In:** `ExpertReplyApproved`; **Out:** `MessageReceived`, `ExpertReplyPublished`, `ExpertReplyPublicationFailed` | `Conversation`, `ChannelAdapter`, `Message`, `Author` |

```mermaid
flowchart TD
    Stage["Stage Configuration"]
    Orchestration["Orchestration"]
    Communication["Experts Communication"]
    Conversations["Conversations"]
    AI["External AI Client"]
    Chat["External Messenger"]

    Stage -->|StageConfigured| Orchestration

    Orchestration -->|SessionStarted, SessionEnded| Communication
    Orchestration -->|ExpertReplyRequested| Communication
    Communication -->|ExpertConnected, ExpertDisconnected| Orchestration
    Communication -->|ExpertReplyReceived, ExpertRequestFailed| Orchestration

    Conversations -->|MessageReceived| Orchestration
    Orchestration -->|ExpertReplyApproved| Conversations
    Conversations -->|ExpertReplyPublished| Orchestration
    Conversations -->|ExpertReplyPublicationFailed| Orchestration

    Communication -.->|"Assignments via ExpertClient"| AI
    AI -.->|"Replies and connection status"| Communication
    Chat -.->|"Incoming messages via ChannelAdapter"| Conversations
    Conversations -.->|"Expert replies via ChannelAdapter"| Chat
```

Суцільні стрілки — події між BC; пунктирні — технічний обмін із зовнішніми системами. External AI Client та External Messenger не є BC нашої системи.

Черга відповідей розташована всередині Orchestration: підготовка відповідей може відбуватися паралельно, а публікація — у порядку, визначеному оркестратором.

Experts Communication потребує PoC: інтеграцію з жодним AI-чатом поки не підтверджено ні через MCP Events, ні через Claude Code Channels, ні через MCP long polling.

## Будова контекстів

Систему організовано як модульний моноліт: кожен BC має окрему теку, пошарову структуру та використовує гексагональну архітектуру (порти й адаптери) для відокремлення бізнес-логіки від інфраструктури й зовнішніх систем.

Структура каталогів від кореня solution:

```text
BC/
├── StageConfiguration/              # Налаштування сцени, команд та експертів
├── Orchestration/                   # Керування сесіями, контекстом і порядком відповідей
├── ExpertsCommunication/            # Взаємодія з AI-клієнтами експертів
└── Conversations/                   # Повідомлення та публікація відповідей у зовнішніх чатах
```

Приклад внутрішньої структури BC:

```text
ExpertsCommunication/
├── README.md                              # Призначення BC, терміни та події
├── ExpertsCommunicationRegistration.cs    # Реєстрація сервісів і адаптерів у DI
│
├── Interfaces/                            # Інтерфейси — контракти поведінки
│   ├── Services/                          # Інтерфейси бізнес-сервісів за потреби
│   ├── Repositories/                      # Інтерфейси репозиторіїв та IUnitOfWork
│   └── Integrations/                      # Порти взаємодії із зовнішніми системами
│
├── Services/                              # Бізнес-сценарії; робота через інтерфейси залежностей
│
├── Repositories/                          # Реалізації зберігання даних, UoW та DbContext
│   ├── Configurations/                    # Налаштування мапінгу сутностей EF
│   └── Migrations/                        # Міграції DbContext цього BC
│
├── Integrations/                          # Вхідні та вихідні адаптери зовнішніх систем
│   └── McpAdapter/                        # Обмін з AI-клієнтами через MCP
│       └── Tools/                         # MCP-інструменти, доступні AI-клієнтам
│
├── Models/                                # Доменні моделі цього BC
│
├── Dto/                                   # DTO для обміну між BC
│
└── Http/                                  # Вхідний HTTP-адаптер
    ├── Controllers/                       # Контролери, що викликають сервіси
    ├── Requests/                          # DTO вхідних HTTP-запитів
    └── Responses/                         # DTO HTTP-відповідей
```

Інтерфейс не є обов’язковим для кожного сервісу бізнес-логіки. Якщо сервіс потрібен іншому BC, його інтерфейс розміщуємо в `Interfaces/Services/` контексту-власника, а реалізацію підключаємо через DI. Інший контекст використовує цей інтерфейс без звернення до внутрішньої реалізації сервісу.

HTTP-контролери та MCP-інструменти викликають сервіси без дублювання бізнес-логіки. Окремої теки `Mcp/` немає: MCP-адаптер розміщуємо в `Integrations/McpAdapter/`. Обмін завданнями та відповідями є двонаправленим на рівні системи; конкретний механізм доставлення завдань експертам потребує PoC.

Адаптери розміщуємо в контекстах, яким вони належать: `McpAdapter` — в `ExpertsCommunication`, `TelegramAdapter` та `ZoomAdapter` — у `Conversations`.

Теки створюємо лише за потреби конкретного BC. Наприклад, `ExpertsCommunication` можуть бути не потрібні `Repositories`, `Services`, `Http`. Назва файла DI реєстрації відповідає назві контексту: `StageConfigurationRegistration.cs`, `OrchestrationRegistration.cs`, `ExpertsCommunicationRegistration.cs`, `ConversationsRegistration.cs`.
