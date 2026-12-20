namespace System.Runtime.InteropServices;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = false)]
internal sealed class _003C70427707_002D3195_002D4f3b_002Db1ea_002D97366d5a612b_003ELibraryImportAttribute : Attribute
{
	public string LibraryName { get; }

	public string? EntryPoint { get; set; }

	public _003C70427707_002D3195_002D4f3b_002Db1ea_002D97366d5a612b_003EStringMarshalling StringMarshalling { get; set; }

	public Type? StringMarshallingCustomType { get; set; }

	public bool SetLastError { get; set; }

	public _003C70427707_002D3195_002D4f3b_002Db1ea_002D97366d5a612b_003ELibraryImportAttribute(string libraryName)
	{
		LibraryName = libraryName;
	}
}
