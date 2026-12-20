using System.Runtime.InteropServices;

namespace Microsoft.IdentityModel.JsonWebTokens;

[StructLayout(LayoutKind.Sequential, Size = 1)]
internal struct JwtHeaderParameterNames
{
	public const string Alg = "alg";

	public const string Cty = "cty";

	public const string Enc = "enc";

	public const string IV = "iv";

	public const string Jku = "jku";

	public const string Jwk = "jwk";

	public const string Kid = "kid";

	public const string Typ = "typ";

	public const string X5c = "x5c";

	public const string X5t = "x5t";

	public const string X5u = "x5u";

	public const string Zip = "zip";
}
