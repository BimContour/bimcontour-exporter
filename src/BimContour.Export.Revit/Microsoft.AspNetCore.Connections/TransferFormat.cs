using System;

namespace Microsoft.AspNetCore.Connections;

[Flags]
internal enum TransferFormat
{
	Binary = 1,
	Text = 2
}
