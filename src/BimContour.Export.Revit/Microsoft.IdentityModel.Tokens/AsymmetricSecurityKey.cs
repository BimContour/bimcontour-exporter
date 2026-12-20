using System;

namespace Microsoft.IdentityModel.Tokens;

internal abstract class AsymmetricSecurityKey : SecurityKey
{
	[Obsolete("HasPrivateKey method is deprecated, please use PrivateKeyStatus.")]
	public abstract bool HasPrivateKey { get; }

	public abstract PrivateKeyStatus PrivateKeyStatus { get; }

	public AsymmetricSecurityKey()
	{
	}

	internal AsymmetricSecurityKey(SecurityKey key)
		: base(key)
	{
	}
}
