using System;

namespace Microsoft.Net.Http.Server;

internal static class NclUtilities
{
	internal static bool HasShutdownStarted
	{
		get
		{
			if (!Environment.HasShutdownStarted)
			{
				return AppDomain.CurrentDomain.IsFinalizingForUnload();
			}
			return true;
		}
	}
}
