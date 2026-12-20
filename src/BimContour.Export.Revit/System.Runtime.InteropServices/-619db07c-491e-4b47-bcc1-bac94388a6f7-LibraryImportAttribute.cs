namespace System.Runtime.InteropServices;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = false)]
internal sealed class _003C619db07c_002D491e_002D4b47_002Dbcc1_002Dbac94388a6f7_003ELibraryImportAttribute : Attribute
{
	public string LibraryName { get; }

	public string? EntryPoint { get; set; }

	public _003C619db07c_002D491e_002D4b47_002Dbcc1_002Dbac94388a6f7_003EStringMarshalling StringMarshalling { get; set; }

	public Type? StringMarshallingCustomType { get; set; }

	public bool SetLastError { get; set; }

	public _003C619db07c_002D491e_002D4b47_002Dbcc1_002Dbac94388a6f7_003ELibraryImportAttribute(string libraryName)
	{
		LibraryName = libraryName;
	}
}
