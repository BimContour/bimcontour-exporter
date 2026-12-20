namespace System.Runtime.InteropServices;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = false)]
internal sealed class _003C21bf1609_002D54f0_002D456f_002D954f_002D4e2ea82b8019_003ELibraryImportAttribute : Attribute
{
	public string LibraryName { get; }

	public string EntryPoint { get; set; }

	public _003C21bf1609_002D54f0_002D456f_002D954f_002D4e2ea82b8019_003EStringMarshalling StringMarshalling { get; set; }

	public Type StringMarshallingCustomType { get; set; }

	public bool SetLastError { get; set; }

	public _003C21bf1609_002D54f0_002D456f_002D954f_002D4e2ea82b8019_003ELibraryImportAttribute(string libraryName)
	{
		LibraryName = libraryName;
	}
}
