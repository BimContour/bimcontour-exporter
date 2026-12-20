namespace System.Runtime.InteropServices;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = false)]
internal sealed class _003C9b4d879f_002Db961_002D4513_002Db276_002D2ce224b47007_003ELibraryImportAttribute : Attribute
{
	public string LibraryName { get; }

	public string? EntryPoint { get; set; }

	public _003C9b4d879f_002Db961_002D4513_002Db276_002D2ce224b47007_003EStringMarshalling StringMarshalling { get; set; }

	public Type? StringMarshallingCustomType { get; set; }

	public bool SetLastError { get; set; }

	public _003C9b4d879f_002Db961_002D4513_002Db276_002D2ce224b47007_003ELibraryImportAttribute(string libraryName)
	{
		LibraryName = libraryName;
	}
}
