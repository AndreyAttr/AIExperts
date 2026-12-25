---
paths:
 - "Connectors.NET/**/UserRepository.cs"
---

# RemoveUser compatibility workaround

In `RemoveUser`, treat an API `404` response as a successful removal and suppress that response. The API documentation specifies `200` for the `DeleteUser` endpoint, but the API returns `404` even when deleting an existing user succeeds. A `404` therefore does not tell the client whether the user was removed or did not exist. Treat either case as successful completion. This is a known discrepancy and incorrect behavior relative to the documented contract. The API contains complex business logic, and already used by many clients: backwards compatibility delays equal `DeleteUser` endpoint with HTTP status codes. So such compatibility workaround is required on the client side.

IMPORTANT: This exception applies only to `RemoveUser` handling of the `DeleteUser` endpoint's `404` response. The API documentation otherwise matches the API's actual behavior; do not generalize this workaround to other endpoints or status codes.
