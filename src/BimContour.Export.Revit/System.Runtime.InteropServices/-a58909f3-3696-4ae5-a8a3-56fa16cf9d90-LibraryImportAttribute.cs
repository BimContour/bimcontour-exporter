namespace System.Runtime.InteropServices;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = false)]
internal sealed class _003Ca58909f3_002D3696_002D4ae5_002Da8a3_002D56fa16cf9d90_003ELibraryImportAttribute : Attribute
{
	public string LibraryName { get; }

	public string? EntryPoint { get; set; }

	public _003Ca58909f3_002D3696_002D4ae5_002Da8a3_002D56fa16cf9d90_003EStringMarshalling StringMarshalling { get; set; }

	public Type? StringMarshallingCustomType { get; set; }

	public bool SetLastError { get; set; }

	public _003Ca58909f3_002D3696_002D4ae5_002Da8a3_002D56fa16cf9d90_003ELibraryImportAttribute(string libraryName)
	{
		LibraryName = libraryName;
	}
}
