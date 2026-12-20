using System;

namespace Microsoft.Net.Http.Server;

[Flags]
internal enum AuthenticationSchemes
{
	None = 0,
	Basic = 1,
	NTLM = 4,
	Negotiate = 8,
	Kerberos = 0x10
}
