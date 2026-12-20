using System;
using System.Runtime.InteropServices;

namespace Microsoft.Net.Http.Server;

internal static class UnsafeNclNativeMethods
{
	internal static class ErrorCodes
	{
		internal const uint ERROR_SUCCESS = 0u;

		internal const uint ERROR_HANDLE_EOF = 38u;

		internal const uint ERROR_NOT_SUPPORTED = 50u;

		internal const uint ERROR_INVALID_PARAMETER = 87u;

		internal const uint ERROR_ALREADY_EXISTS = 183u;

		internal const uint ERROR_MORE_DATA = 234u;

		internal const uint ERROR_OPERATION_ABORTED = 995u;

		internal const uint ERROR_IO_PENDING = 997u;

		internal const uint ERROR_NOT_FOUND = 1168u;

		internal const uint ERROR_CONNECTION_INVALID = 1229u;
	}

	[Flags]
	internal enum FileCompletionNotificationModes : byte
	{
		None = 0,
		SkipCompletionPortOnSuccess = 1,
		SkipSetEventOnHandle = 2
	}

	internal static class SafeNetHandles
	{
		[DllImport("secur32.dll", ExactSpelling = true, SetLastError = true)]
		internal static extern int FreeContextBuffer([In] IntPtr contextBuffer);

		[DllImport("secur32.dll", ExactSpelling = true, SetLastError = true)]
		internal unsafe static extern int QueryContextAttributesW(ref SSPIHandle contextHandle, [In] ContextAttribute attribute, [In] void* buffer);

		[DllImport("kernel32.dll", ExactSpelling = true, SetLastError = true)]
		internal static extern bool CloseHandle(IntPtr handle);

		[DllImport("kernel32.dll", ExactSpelling = true, SetLastError = true)]
		internal static extern SafeLocalFree LocalAlloc(int uFlags, UIntPtr sizetdwBytes);

		[DllImport("kernel32.dll", EntryPoint = "LocalAlloc", SetLastError = true)]
		internal static extern SafeLocalFreeChannelBinding LocalAllocChannelBinding(int uFlags, UIntPtr sizetdwBytes);

		[DllImport("kernel32.dll", ExactSpelling = true, SetLastError = true)]
		internal static extern IntPtr LocalFree(IntPtr handle);

		[DllImport("kernel32.dll", CharSet = CharSet.Unicode, ExactSpelling = true, SetLastError = true)]
		internal unsafe static extern SafeLoadLibrary LoadLibraryExW([In] string lpwLibFileName, [In] void* hFile, [In] uint dwFlags);

		[DllImport("kernel32.dll", ExactSpelling = true, SetLastError = true)]
		internal static extern bool FreeLibrary([In] IntPtr hModule);
	}

	internal static class TokenBinding
	{
		internal struct TOKENBINDING_RESULT_DATA
		{
			public uint identifierSize;

			public unsafe TOKENBINDING_IDENTIFIER* identifierData;

			public TOKENBINDING_EXTENSION_FORMAT extensionFormat;

			public uint extensionSize;

			public IntPtr extensionData;
		}

		internal struct TOKENBINDING_IDENTIFIER
		{
			public TOKENBINDING_TYPE bindingType;

			public TOKENBINDING_HASH_ALGORITHM hashAlgorithm;

			public TOKENBINDING_SIGNATURE_ALGORITHM signatureAlgorithm;
		}

		internal enum TOKENBINDING_TYPE : byte
		{
			TOKENBINDING_TYPE_PROVIDED,
			TOKENBINDING_TYPE_REFERRED
		}

		internal enum TOKENBINDING_HASH_ALGORITHM : byte
		{
			TOKENBINDING_HASH_ALGORITHM_SHA256 = 4
		}

		internal enum TOKENBINDING_SIGNATURE_ALGORITHM : byte
		{
			TOKENBINDING_SIGNATURE_ALGORITHM_RSA = 1,
			TOKENBINDING_SIGNATURE_ALGORITHM_ECDSAP256 = 3
		}

		internal enum TOKENBINDING_EXTENSION_FORMAT
		{
			TOKENBINDING_EXTENSION_FORMAT_UNDEFINED
		}

		internal struct TOKENBINDING_RESULT_LIST
		{
			public uint resultCount;

			public unsafe TOKENBINDING_RESULT_DATA* resultData;
		}
	}

	[StructLayout(LayoutKind.Sequential)]
	internal class SECURITY_ATTRIBUTES
	{
		public int nLength = 12;

		public SafeLocalMemHandle lpSecurityDescriptor = new SafeLocalMemHandle(IntPtr.Zero, ownsHandle: false);

		public bool bInheritHandle;
	}

	private const string KERNEL32 = "kernel32.dll";

	private const string SECUR32 = "secur32.dll";

	private const string TOKENBINDING = "tokenbinding.dll";

	[DllImport("kernel32.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true, SetLastError = true)]
	internal static extern uint CancelIoEx(SafeHandle handle, SafeNativeOverlapped overlapped);

	[DllImport("kernel32.dll", CallingConvention = CallingConvention.StdCall, ExactSpelling = true, SetLastError = true)]
	internal static extern bool SetFileCompletionNotificationModes(SafeHandle handle, FileCompletionNotificationModes modes);

	[DllImport("tokenbinding.dll", CallingConvention = CallingConvention.StdCall, CharSet = CharSet.Unicode)]
	public unsafe static extern int TokenBindingVerifyMessage([In] byte* tokenBindingMessage, [In] uint tokenBindingMessageSize, [In] char* keyType, [In] byte* tlsUnique, [In] uint tlsUniqueSize, out HeapAllocHandle resultList);

	[DllImport("kernel32.dll", SetLastError = true)]
	internal static extern IntPtr GetProcessHeap();

	[DllImport("kernel32.dll", SetLastError = true)]
	internal static extern bool HeapFree([In] IntPtr hHeap, [In] uint dwFlags, [In] IntPtr lpMem);
}
