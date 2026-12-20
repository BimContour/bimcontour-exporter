using System.Runtime.InteropServices;

namespace System.Runtime;

internal interface IOSPlatformProvider
{
	OSPlatform GetCurrentOSPlatform();
}
