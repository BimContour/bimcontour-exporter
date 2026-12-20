using System.ComponentModel;
using System.Runtime.InteropServices;

namespace Microsoft.Net.Http.Server;

internal class WebListenerException : Win32Exception
{
	public override int ErrorCode => NativeErrorCode;

	internal WebListenerException()
		: base(Marshal.GetLastWin32Error())
	{
	}

	internal WebListenerException(int errorCode)
		: base(errorCode)
	{
	}

	internal WebListenerException(int errorCode, string message)
		: base(errorCode, message)
	{
	}
}
