using System;
using System.Runtime.InteropServices;

namespace Microsoft.Net.Http.Server;

[StructLayout(LayoutKind.Sequential, Pack = 1)]
internal struct SSPIHandle
{
	private IntPtr handleHi;

	private IntPtr handleLo;

	public bool IsZero
	{
		get
		{
			if (handleHi == IntPtr.Zero)
			{
				return handleLo == IntPtr.Zero;
			}
			return false;
		}
	}

	internal void SetToInvalid()
	{
		handleHi = IntPtr.Zero;
		handleLo = IntPtr.Zero;
	}

	public override string ToString()
	{
		return handleHi.ToString("x") + ":" + handleLo.ToString("x");
	}
}
