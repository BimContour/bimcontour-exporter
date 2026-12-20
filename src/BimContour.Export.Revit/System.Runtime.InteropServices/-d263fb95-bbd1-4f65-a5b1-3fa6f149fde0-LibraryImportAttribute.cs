namespace System.Runtime.InteropServices;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = false)]
internal sealed class _003Cd263fb95_002Dbbd1_002D4f65_002Da5b1_002D3fa6f149fde0_003ELibraryImportAttribute : Attribute
{
	public string LibraryName { get; }

	public string? EntryPoint { get; set; }

	public _003Cd263fb95_002Dbbd1_002D4f65_002Da5b1_002D3fa6f149fde0_003EStringMarshalling StringMarshalling { get; set; }

	public Type? StringMarshallingCustomType { get; set; }

	public bool SetLastError { get; set; }

	public _003Cd263fb95_002Dbbd1_002D4f65_002Da5b1_002D3fa6f149fde0_003ELibraryImportAttribute(string libraryName)
	{
		LibraryName = libraryName;
	}
}
