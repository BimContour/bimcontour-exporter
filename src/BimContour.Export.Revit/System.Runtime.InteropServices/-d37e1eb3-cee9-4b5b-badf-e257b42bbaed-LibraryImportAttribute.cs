namespace System.Runtime.InteropServices;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = false)]
internal sealed class _003Cd37e1eb3_002Dcee9_002D4b5b_002Dbadf_002De257b42bbaed_003ELibraryImportAttribute : Attribute
{
	public string LibraryName { get; }

	public string EntryPoint { get; set; }

	public _003Cd37e1eb3_002Dcee9_002D4b5b_002Dbadf_002De257b42bbaed_003EStringMarshalling StringMarshalling { get; set; }

	public Type StringMarshallingCustomType { get; set; }

	public bool SetLastError { get; set; }

	public _003Cd37e1eb3_002Dcee9_002D4b5b_002Dbadf_002De257b42bbaed_003ELibraryImportAttribute(string libraryName)
	{
		LibraryName = libraryName;
	}
}
