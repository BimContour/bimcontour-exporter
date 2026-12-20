using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

[CompilerGenerated]
internal sealed class _003C0ba3c17a_002D56a0_002D430a_002D9e6c_002Da8bd8d0930a3_003E_003CPrivateImplementationDetails_003E
{
	[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 24)]
	internal struct __StaticArrayInitTypeSize_003D24
	{
	}

	internal static readonly __StaticArrayInitTypeSize_003D24 _0C6A9A02BE5F7EB53FB20C6B5B3C610B857B50E630614FEC5F4BFCD7FC6F1567/* Not supported: data(00 00 00 00 02 00 00 00 01 00 00 00 00 00 00 00 03 00 00 00 02 00 00 00) */;

	internal static uint ComputeStringHash(string s)
	{
		uint num = default;
		if (s != null)
		{
			num = 2166136261u;
			for (int i = 0; i < s.Length; i++)
			{
				num = (s[i] ^ num) * 16777619;
			}
		}
		return num;
	}
}
