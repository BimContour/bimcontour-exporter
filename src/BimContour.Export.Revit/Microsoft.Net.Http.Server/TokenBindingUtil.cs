using System;
using System.Runtime.InteropServices;

namespace Microsoft.Net.Http.Server;

internal static class TokenBindingUtil
{
	private unsafe static byte[] ExtractIdentifierBlob(UnsafeNclNativeMethods.TokenBinding.TOKENBINDING_RESULT_DATA* pTokenBindingResultData)
	{
		byte[] array = new byte[checked(pTokenBindingResultData->identifierSize - 1)];
		Marshal.Copy((IntPtr)(&pTokenBindingResultData->identifierData->hashAlgorithm), array, 0, array.Length);
		return array;
	}

	public unsafe static byte[] GetProvidedTokenIdFromBindingInfo(HttpApi.HTTP_REQUEST_TOKEN_BINDING_INFO* pTokenBindingInfo, out byte[] referredId)
	{
		byte[] array = null;
		referredId = null;
		HeapAllocHandle resultList = null;
		if (UnsafeNclNativeMethods.TokenBindingVerifyMessage(pTokenBindingInfo->TokenBinding, pTokenBindingInfo->TokenBindingSize, pTokenBindingInfo->KeyType, pTokenBindingInfo->TlsUnique, pTokenBindingInfo->TlsUniqueSize, out resultList) != 0 || resultList == null || resultList.IsInvalid)
		{
			return null;
		}
		using (resultList)
		{
			UnsafeNclNativeMethods.TokenBinding.TOKENBINDING_RESULT_LIST* ptr = (UnsafeNclNativeMethods.TokenBinding.TOKENBINDING_RESULT_LIST*)(void*)resultList.DangerousGetHandle();
			for (int i = 0; i < ptr->resultCount; i++)
			{
				UnsafeNclNativeMethods.TokenBinding.TOKENBINDING_RESULT_DATA* ptr2 = ptr->resultData + i;
				if (ptr2->identifierData->bindingType == UnsafeNclNativeMethods.TokenBinding.TOKENBINDING_TYPE.TOKENBINDING_TYPE_PROVIDED)
				{
					if (array != null)
					{
						return null;
					}
					array = ExtractIdentifierBlob(ptr2);
				}
				else if (ptr2->identifierData->bindingType == UnsafeNclNativeMethods.TokenBinding.TOKENBINDING_TYPE.TOKENBINDING_TYPE_REFERRED)
				{
					if (referredId != null)
					{
						return null;
					}
					referredId = ExtractIdentifierBlob(ptr2);
				}
			}
			return array;
		}
	}
}
