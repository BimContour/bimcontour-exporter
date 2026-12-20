using System.Buffers;

namespace Microsoft.AspNetCore.Internal;

internal static class _003C49140aef_002D0aaa_002D449f_002D83cb_002D82aedbbf800b_003ETextMessageFormatter
{
	public const byte RecordSeparator = 30;

	public static void WriteRecordSeparator(IBufferWriter<byte> output)
	{
		output.GetSpan(1)[0] = 30;
		output.Advance(1);
	}
}
