using System;
using System.Security.Cryptography;
using Microsoft.IdentityModel.Logging;

namespace Microsoft.IdentityModel.Tokens;

internal class SymmetricSignatureProvider : SignatureProvider
{
	private bool _disposed;

	private KeyedHashAlgorithm _keyedHash;

	private object _signLock = new object();

	private object _verifyLock = new object();

	public static readonly int DefaultMinimumSymmetricKeySizeInBits = 128;

	private int _minimumSymmetricKeySizeInBits = DefaultMinimumSymmetricKeySizeInBits;

	public int MinimumSymmetricKeySizeInBits
	{
		get
		{
			return _minimumSymmetricKeySizeInBits;
		}
		set
		{
			if (value < DefaultMinimumSymmetricKeySizeInBits)
			{
				throw LogHelper.LogExceptionMessage(new ArgumentOutOfRangeException("value", LogHelper.FormatInvariant("IDX10628: Cannot set the MinimumSymmetricKeySizeInBits to less than '{0}'.", DefaultMinimumSymmetricKeySizeInBits)));
			}
			_minimumSymmetricKeySizeInBits = value;
		}
	}

	private KeyedHashAlgorithm KeyedHashAlgorithm
	{
		get
		{
			if (_keyedHash == null)
			{
				try
				{
					_keyedHash = GetKeyedHashAlgorithm(GetKeyBytes(Key), Algorithm);
				}
				catch (Exception innerException)
				{
					throw LogHelper.LogExceptionMessage(new InvalidOperationException(LogHelper.FormatInvariant("IDX10677: GetKeyedHashAlgorithm threw, key: {0}, algorithm {1}.", Key, Algorithm ?? "null"), innerException));
				}
			}
			return _keyedHash;
		}
	}

	public SymmetricSignatureProvider(SecurityKey key, string algorithm)
		: this(key, algorithm, willCreateSignatures: true)
	{
	}

	public SymmetricSignatureProvider(SecurityKey key, string algorithm, bool willCreateSignatures)
		: base(key, algorithm)
	{
		if (!key.CryptoProviderFactory.IsSupportedAlgorithm(algorithm, key))
		{
			throw LogHelper.LogExceptionMessage(new NotSupportedException(LogHelper.FormatInvariant("IDX10634: Unable to create the SignatureProvider.\nAlgorithm: '{0}', SecurityKey: '{1}'\n is not supported. The list of supported algorithms is available here: https://aka.ms/IdentityModel/supported-algorithms", algorithm ?? "null", key)));
		}
		if (key.KeySize < MinimumSymmetricKeySizeInBits)
		{
			throw LogHelper.LogExceptionMessage(new ArgumentOutOfRangeException("KeySize", LogHelper.FormatInvariant("IDX10603: Decryption failed. Keys tried: '{0}'.\nExceptions caught:\n '{1}'.\ntoken: '{2}'", algorithm ?? "null", MinimumSymmetricKeySizeInBits, key.KeySize)));
		}
		WillCreateSignatures = willCreateSignatures;
	}

	protected virtual byte[] GetKeyBytes(SecurityKey key)
	{
		if (key == null)
		{
			throw LogHelper.LogArgumentNullException("key");
		}
		if (key is SymmetricSecurityKey symmetricSecurityKey)
		{
			return symmetricSecurityKey.Key;
		}
		if (key is JsonWebKey { K: not null, Kty: "oct" } jsonWebKey)
		{
			return Base64UrlEncoder.DecodeBytes(jsonWebKey.K);
		}
		throw LogHelper.LogExceptionMessage(new ArgumentException(LogHelper.FormatInvariant("IDX10667: Unable to obtain required byte array for KeyHashAlgorithm from SecurityKey: '{0}'.", key)));
	}

	protected virtual KeyedHashAlgorithm GetKeyedHashAlgorithm(byte[] keyBytes, string algorithm)
	{
		if (_keyedHash == null)
		{
			try
			{
				_keyedHash = Key.CryptoProviderFactory.CreateKeyedHashAlgorithm(keyBytes, algorithm);
			}
			catch (Exception innerException)
			{
				throw LogHelper.LogExceptionMessage(new InvalidOperationException(LogHelper.FormatInvariant("IDX10677: GetKeyedHashAlgorithm threw, key: {0}, algorithm {1}.", Key, algorithm ?? "null"), innerException));
			}
		}
		return _keyedHash;
	}

	public override byte[] Sign(byte[] input)
	{
		if (input == null || input.Length == 0)
		{
			throw LogHelper.LogArgumentNullException("input");
		}
		if (_disposed)
		{
			CryptoProviderCache?.TryRemove(this);
			throw LogHelper.LogExceptionMessage(new ObjectDisposedException(typeof(SymmetricSignatureProvider).ToString()));
		}
		LogHelper.LogInformation("IDX10642: Creating signature using the input: '{0}'.", input);
		try
		{
			lock (_signLock)
			{
				return KeyedHashAlgorithm.ComputeHash(input);
			}
		}
		catch
		{
			CryptoProviderCache?.TryRemove(this);
			throw;
		}
	}

	public override bool Verify(byte[] input, byte[] signature)
	{
		if (input == null || input.Length == 0)
		{
			throw LogHelper.LogArgumentNullException("input");
		}
		if (signature == null || signature.Length == 0)
		{
			throw LogHelper.LogArgumentNullException("signature");
		}
		if (_disposed)
		{
			CryptoProviderCache?.TryRemove(this);
			throw LogHelper.LogExceptionMessage(new ObjectDisposedException(typeof(SymmetricSignatureProvider).ToString()));
		}
		LogHelper.LogInformation("IDX10643: Comparing the signature created over the input with the token signature: '{0}'.", input);
		try
		{
			lock (_verifyLock)
			{
				return Utility.AreEqual(signature, KeyedHashAlgorithm.ComputeHash(input));
			}
		}
		catch
		{
			CryptoProviderCache?.TryRemove(this);
			throw;
		}
	}

	public bool Verify(byte[] input, byte[] signature, int length)
	{
		if (input == null || input.Length == 0)
		{
			throw LogHelper.LogArgumentNullException("input");
		}
		if (signature == null || signature.Length == 0)
		{
			throw LogHelper.LogArgumentNullException("signature");
		}
		if (length < 1)
		{
			throw LogHelper.LogExceptionMessage(new ArgumentException(LogHelper.FormatInvariant("IDX10655: 'length' must be greater than 1: '{0}'", length)));
		}
		if (_disposed)
		{
			CryptoProviderCache?.TryRemove(this);
			throw LogHelper.LogExceptionMessage(new ObjectDisposedException(typeof(SymmetricSignatureProvider).ToString()));
		}
		LogHelper.LogInformation("IDX10643: Comparing the signature created over the input with the token signature: '{0}'.", input);
		try
		{
			lock (_verifyLock)
			{
				return Utility.AreEqual(signature, KeyedHashAlgorithm.ComputeHash(input), length);
			}
		}
		catch
		{
			CryptoProviderCache?.TryRemove(this);
			throw;
		}
	}

	protected override void Dispose(bool disposing)
	{
		if (!_disposed)
		{
			_disposed = true;
			CryptoProviderCache?.TryRemove(this);
			if (disposing && _keyedHash != null)
			{
				_keyedHash.Dispose();
				_keyedHash = null;
			}
		}
	}
}
