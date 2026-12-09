using System.Net;

namespace Connectors.NET.API.UoW.Repositories;

public class UserRepository
{
	public Task<bool> RemoveUser(string userId)
	{
		// Dummy: emulates a call to https://testdomain.com/api/DeleteUser
		HttpStatusCode statusCode = HttpStatusCode.NotFound;

		// Compatibility workaround: DeleteUser returns 404 even when the removal succeeds,
		// so 404 is treated as a successful removal (per AGENTS.md).
		bool removed = statusCode == HttpStatusCode.OK || statusCode == HttpStatusCode.NotFound;

		return Task.FromResult(removed);
	}
}
