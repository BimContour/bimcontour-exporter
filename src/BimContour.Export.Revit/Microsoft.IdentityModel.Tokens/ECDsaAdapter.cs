using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using Microsoft.IdentityModel.Logging;

namespace Microsoft.IdentityModel.Tokens;

internal class ECDsaAdapter
{
	private enum KeyBlobMagicNumber : uint
	{
		BCRYPT_ECDSA_PUBLIC_P256_MAGIC = 827540293u,
		BCRYPT_ECDSA_PUBLIC_P384_MAGIC = 861094725u,
		BCRYPT_ECDSA_PUBLIC_P521_MAGIC = 894649157u,
		BCRYPT_ECDSA_PRIVATE_P256_MAGIC = 844317509u,
		BCRYPT_ECDSA_PRIVATE_P384_MAGIC = 877871941u,
		BCRYPT_ECDSA_PRIVATE_P521_MAGIC = 911426373u
	}

	internal readonly CreateECDsaDelegate CreateECDsaFunction;

	internal static ECDsaAdapter Instance;

	static ECDsaAdapter()
	{
		Instance = new ECDsaAdapter();
	}

	internal ECDsaAdapter()
	{
		CreateECDsaFunction = CreateECDsaUsingCNGKey;
	}

	internal ECDsa CreateECDsa(JsonWebKey jsonWebKey, bool usePrivateKey)
	{
		if (CreateECDsaFunction != null)
		{
			return CreateECDsaFunction(jsonWebKey, usePrivateKey);
		}
		throw LogHelper.LogExceptionMessage(new PlatformNotSupportedException("IDX10690: ECDsa creation is not supported by NETSTANDARD1.4, when running on platforms other than Windows. For more details, see https://aka.ms/IdentityModel/create-ecdsa"));
	}

	private ECDsa CreateECDsaUsingCNGKey(JsonWebKey jsonWebKey, bool usePrivateKey)
	{
		if (jsonWebKey == null)
		{
			throw LogHelper.LogArgumentNullException("jsonWebKey");
		}
		if (jsonWebKey.Crv == null)
		{
			throw LogHelper.LogArgumentNullException("Crv");
		}
		if (jsonWebKey.X == null)
		{
			throw LogHelper.LogArgumentNullException("X");
		}
		if (jsonWebKey.Y == null)
		{
			throw LogHelper.LogArgumentNullException("Y");
		}
		GCHandle gCHandle = default;
		try
		{
			uint magicValue = GetMagicValue(jsonWebKey.Crv, usePrivateKey);
			uint keyByteCount = GetKeyByteCount(jsonWebKey.Crv);
			byte[] array = ((!usePrivateKey) ? new byte[2 * keyByteCount + 2 * Marshal.SizeOf<uint>()] : new byte[3 * keyByteCount + 2 * Marshal.SizeOf<uint>()]);
			gCHandle = GCHandle.Alloc(array, GCHandleType.Pinned);
			IntPtr intPtr = gCHandle.AddrOfPinnedObject();
			byte[] array2 = Base64UrlEncoder.DecodeBytes(jsonWebKey.X);
			if (array2.Length > keyByteCount)
			{
				throw LogHelper.LogExceptionMessage(new ArgumentOutOfRangeException("x.Length", LogHelper.FormatInvariant("IDX10675: The byte count of '{0}' must be less than or equal to '{1}', but was {2}.", "x", keyByteCount, array2.Length)));
			}
			byte[] array3 = Base64UrlEncoder.DecodeBytes(jsonWebKey.Y);
			if (array3.Length > keyByteCount)
			{
				throw LogHelper.LogExceptionMessage(new ArgumentOutOfRangeException("y.Length", LogHelper.FormatInvariant("IDX10675: The byte count of '{0}' must be less than or equal to '{1}', but was {2}.", "y", keyByteCount, array3.Length)));
			}
			Marshal.WriteInt64(intPtr, 0, magicValue);
			Marshal.WriteInt64(intPtr, 4, keyByteCount);
			int num = 8;
			byte[] array4 = array2;
			foreach (byte val in array4)
			{
				Marshal.WriteByte(intPtr, num++, val);
			}
			array4 = array3;
			foreach (byte val2 in array4)
			{
				Marshal.WriteByte(intPtr, num++, val2);
			}
			if (usePrivateKey)
			{
				if (jsonWebKey.D == null)
				{
					throw LogHelper.LogArgumentNullException("D");
				}
				byte[] array5 = Base64UrlEncoder.DecodeBytes(jsonWebKey.D);
				if (array5.Length > keyByteCount)
				{
					throw LogHelper.LogExceptionMessage(new ArgumentOutOfRangeException("d.Length", LogHelper.FormatInvariant("IDX10675: The byte count of '{0}' must be less than or equal to '{1}', but was {2}.", "d", keyByteCount, array5.Length)));
				}
				array4 = array5;
				foreach (byte val3 in array4)
				{
					Marshal.WriteByte(intPtr, num++, val3);
				}
				Marshal.Copy(intPtr, array, 0, array.Length);
				using CngKey key = CngKey.Import(array, CngKeyBlobFormat.EccPrivateBlob);
				return new ECDsaCng(key);
			}
			Marshal.Copy(intPtr, array, 0, array.Length);
			using CngKey key2 = CngKey.Import(array, CngKeyBlobFormat.EccPublicBlob);
			return new ECDsaCng(key2);
		}
		catch (Exception inner)
		{
			throw LogHelper.LogExceptionMessage(new CryptographicException("IDX10689: Unable to create an ECDsa object. See inner exception for more details.", inner));
		}
		finally
		{
			if (gCHandle.IsAllocated)
			{
				gCHandle.Free();
			}
		}
	}

	private uint GetKeyByteCount(string curveId)
	{
		if (string.IsNullOrEmpty(curveId))
		{
			throw LogHelper.LogArgumentNullException("curveId");
		}
		switch (curveId)
		{
		case "P-256":
			return 32u;
		case "P-384":
			return 48u;
		case "P-512":
		case "P-521":
			return 66u;
		default:
			throw LogHelper.LogExceptionMessage(new ArgumentException(LogHelper.FormatInvariant("IDX10645: Elliptical Curve not supported for curveId: '{0}'", curveId)));
		}
	}

	private int GetKeySize(string curveId)
	{
		if (string.IsNullOrEmpty(curveId))
		{
			throw LogHelper.LogArgumentNullException("curveId");
		}
		switch (curveId)
		{
		case "P-256":
			return 256;
		case "P-384":
			return 384;
		case "P-512":
		case "P-521":
			return 521;
		default:
			throw LogHelper.LogExceptionMessage(new ArgumentException(LogHelper.FormatInvariant("IDX10645: Elliptical Curve not supported for curveId: '{0}'", curveId)));
		}
	}

	private uint GetMagicValue(string curveId, bool willCreateSignatures)
	{
		if (string.IsNullOrEmpty(curveId))
		{
			throw LogHelper.LogArgumentNullException("curveId");
		}
		switch (curveId)
		{
		case "P-256":
			if (willCreateSignatures)
			{
				return 844317509u;
			}
			return 827540293u;
		case "P-384":
			if (willCreateSignatures)
			{
				return 877871941u;
			}
			return 861094725u;
		case "P-512":
		case "P-521":
			if (willCreateSignatures)
			{
				return 911426373u;
			}
			return 894649157u;
		default:
			throw LogHelper.LogExceptionMessage(new ArgumentException(LogHelper.FormatInvariant("IDX10645: Elliptical Curve not supported for curveId: '{0}'", curveId)));
		}
	}

	[MethodImpl(MethodImplOptions.NoOptimization)]
	private bool SupportsCNGKey()
	{
		try
		{
			_ = CngKeyBlobFormat.EccPrivateBlob;
			return true;
		}
		catch
		{
			return false;
		}
	}
}
