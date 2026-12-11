using System.Net;

namespace Connectors.NET.API.UoW.Repositories;

public class OrderRepository
{
	public Task<Order> GetOrder(string orderId)
	{
		return Task.FromResult(new Order { Id = orderId, IsRemoved = false });
	}
}
