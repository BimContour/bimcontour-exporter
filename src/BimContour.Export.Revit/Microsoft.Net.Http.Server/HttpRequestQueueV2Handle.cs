using Microsoft.Win32.SafeHandles;

namespace Microsoft.Net.Http.Server;

internal sealed class HttpRequestQueueV2Handle : SafeHandleZeroOrMinusOneIsInvalid
{
	private HttpRequestQueueV2Handle()
		: base(ownsHandle: true)
	{
	}

	protected override bool ReleaseHandle()
	{
		return HttpApi.HttpCloseRequestQueue(handle) == 0;
	}
}
