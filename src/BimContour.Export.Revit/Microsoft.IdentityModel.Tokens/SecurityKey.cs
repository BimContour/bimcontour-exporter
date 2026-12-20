using System;
using Microsoft.IdentityModel.Logging;
using Newtonsoft.Json;

namespace Microsoft.IdentityModel.Tokens;

internal abstract class SecurityKey
{
	private CryptoProviderFactory _cryptoProviderFactory;

	[JsonIgnore]
	internal string InternalId { get; } = Guid.NewGuid().ToString();

	public abstract int KeySize { get; }

	[JsonIgnore]
	public virtual string KeyId { get; set; }

	[JsonIgnore]
	public CryptoProviderFactory CryptoProviderFactory
	{
		get
		{
			return _cryptoProviderFactory;
		}
		set
		{
			_cryptoProviderFactory = value ?? throw LogHelper.LogArgumentNullException("value");
		}
	}

	internal SecurityKey(SecurityKey key)
	{
		_cryptoProviderFactory = key._cryptoProviderFactory;
		KeyId = key.KeyId;
	}

	public SecurityKey()
	{
		_cryptoProviderFactory = CryptoProviderFactory.Default;
	}

	public override string ToString()
	{
		return $"{GetType()}, KeyId: '{KeyId}', InternalId: '{InternalId}'.";
	}
}
