using System;
using System.Security.Cryptography;
using Microsoft.IdentityModel.Logging;

namespace Microsoft.IdentityModel.Tokens;

internal class ECDsaSecurityKey : AsymmetricSecurityKey
{
	private bool? _hasPrivateKey;

	public ECDsa ECDsa { get; private set; }

	[Obsolete("HasPrivateKey method is deprecated, please use PrivateKeyStatus.")]
	public override bool HasPrivateKey
	{
		get
		{
			if (!_hasPrivateKey.HasValue)
			{
				try
				{
					ECDsa.SignHash(new byte[20]);
					_hasPrivateKey = true;
				}
				catch (CryptographicException)
				{
					_hasPrivateKey = false;
				}
			}
			return _hasPrivateKey.Value;
		}
	}

	public override PrivateKeyStatus PrivateKeyStatus => PrivateKeyStatus.Unknown;

	public override int KeySize => ECDsa.KeySize;

	internal ECDsaSecurityKey(JsonWebKey webKey, bool usePrivateKey)
		: base(webKey)
	{
		ECDsa = ECDsaAdapter.Instance.CreateECDsa(webKey, usePrivateKey);
		webKey.ConvertedSecurityKey = this;
	}

	public ECDsaSecurityKey(ECDsa ecdsa)
	{
		ECDsa = ecdsa ?? throw LogHelper.LogArgumentNullException("ecdsa");
	}
}
