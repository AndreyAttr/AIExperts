# Orchestration

Керує сесіями, контекстом розмови, вибором експертів і порядком публікації відповідей. Володіє чергою відповідей.

## Словник

`SessionManager`, `Session`, `Participant`, `ConversationContext`, `ExpertRequest`

## Події

- Публікує — `SessionStarted`, `ExpertReplyRequested`, `ExpertReplyApproved`, `SessionEnded`
- Слухає — `StageConfigured`, `MessageReceived`, `ExpertConnected`, `ExpertDisconnected`, `ExpertReplyReceived`, `ExpertRequestFailed`, `ExpertReplyPublished`, `ExpertReplyPublicationFailed`

[Карта контекстів](../../docs/bc-map.md)
