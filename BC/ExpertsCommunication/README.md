# Experts Communication

Передає запити до зовнішніх AI-клієнтів, отримує відповіді та відстежує стан підключення експертів.

## Словник

`ExpertConnection`, `ExpertClient`, `ExpertRequest`, `ExpertReply`

## Події

- Публікує — `ExpertConnected`, `ExpertDisconnected`, `ExpertReplyReceived`, `ExpertRequestFailed`
- Слухає — `SessionStarted`, `ExpertReplyRequested`, `SessionEnded`

[Карта контекстів](../../docs/bc-map.md)
