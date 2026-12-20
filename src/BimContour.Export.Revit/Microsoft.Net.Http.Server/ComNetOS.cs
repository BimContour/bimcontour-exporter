using System;

namespace Microsoft.Net.Http.Server;

internal static class ComNetOS
{
	internal static readonly bool IsWin8orLater;

	static ComNetOS()
	{
		Version version = new Version(6, 2);
		IsWin8orLater = Environment.OSVersion.Version >= version;
	}
}
