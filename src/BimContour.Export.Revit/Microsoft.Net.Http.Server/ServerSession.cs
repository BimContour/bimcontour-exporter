using System;

namespace Microsoft.Net.Http.Server;

internal class ServerSession : IDisposable
{
	public HttpServerSessionHandle Id { get; private set; }

	internal unsafe ServerSession()
	{
		ulong id = 0uL;
		uint num = HttpApi.HttpCreateServerSession(HttpApi.Version, &id, 0u);
		if (num != 0)
		{
			throw new WebListenerException((int)num);
		}
		Id = new HttpServerSessionHandle(id);
	}

	public void Dispose()
	{
		Id.Dispose();
	}
}
