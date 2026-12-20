using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

[CompilerGenerated]
internal sealed class _003C20b56468_002D1c95_002D4bee_002D81f0_002D0c47aa115548_003E_003CPrivateImplementationDetails_003E
{
	[StructLayout(LayoutKind.Explicit, Pack = 1, Size = 32)]
	internal struct __StaticArrayInitTypeSize_003D32
	{
	}

	internal static readonly long _5DBC1A420B61F594A834C83E3DDC229C8AB77FDC/* Not supported: data(A6 A6 A6 A6 A6 A6 A6 A6) */;

	internal static readonly __StaticArrayInitTypeSize_003D32 AE5BD8EFEA5322C4D9986D06680A781392F9A642/* Not supported: data(00 01 02 03 04 05 06 07 08 09 0A 0B 0C 0D 0E 0F 10 11 12 13 14 15 16 17 18 19 1A 1B 1C 1D 1E 1F) */;

	internal static readonly __StaticArrayInitTypeSize_003D32 EBE2DC942175D79D89F5985809CB654F17762E5F/* Not supported: data(1F 1E 1D 1C 1B 1A 19 18 17 16 15 14 13 12 11 10 0F 0E 0D 0C 0B 0A 09 08 07 06 05 04 03 02 01 00) */;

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
