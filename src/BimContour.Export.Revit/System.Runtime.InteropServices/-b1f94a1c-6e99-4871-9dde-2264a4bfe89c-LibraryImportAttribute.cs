namespace System.Runtime.InteropServices;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = false)]
internal sealed class _003Cb1f94a1c_002D6e99_002D4871_002D9dde_002D2264a4bfe89c_003ELibraryImportAttribute : Attribute
{
	public string LibraryName { get; }

	public string EntryPoint { get; set; }

	public _003Cb1f94a1c_002D6e99_002D4871_002D9dde_002D2264a4bfe89c_003EStringMarshalling StringMarshalling { get; set; }

	public Type StringMarshallingCustomType { get; set; }

	public bool SetLastError { get; set; }

	public _003Cb1f94a1c_002D6e99_002D4871_002D9dde_002D2264a4bfe89c_003ELibraryImportAttribute(string libraryName)
	{
		LibraryName = libraryName;
	}
}
