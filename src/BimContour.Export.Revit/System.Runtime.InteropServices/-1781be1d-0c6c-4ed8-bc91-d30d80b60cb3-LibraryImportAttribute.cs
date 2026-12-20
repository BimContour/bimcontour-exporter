namespace System.Runtime.InteropServices;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = false)]
internal sealed class _003C1781be1d_002D0c6c_002D4ed8_002Dbc91_002Dd30d80b60cb3_003ELibraryImportAttribute : Attribute
{
	public string LibraryName { get; }

	public string EntryPoint { get; set; }

	public _003C1781be1d_002D0c6c_002D4ed8_002Dbc91_002Dd30d80b60cb3_003EStringMarshalling StringMarshalling { get; set; }

	public Type StringMarshallingCustomType { get; set; }

	public bool SetLastError { get; set; }

	public _003C1781be1d_002D0c6c_002D4ed8_002Dbc91_002Dd30d80b60cb3_003ELibraryImportAttribute(string libraryName)
	{
		LibraryName = libraryName;
	}
}
