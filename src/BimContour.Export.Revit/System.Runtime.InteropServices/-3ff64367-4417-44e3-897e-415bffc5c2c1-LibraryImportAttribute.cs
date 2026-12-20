namespace System.Runtime.InteropServices;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = false)]
internal sealed class _003C3ff64367_002D4417_002D44e3_002D897e_002D415bffc5c2c1_003ELibraryImportAttribute : Attribute
{
	public string LibraryName { get; }

	public string EntryPoint { get; set; }

	public _003C3ff64367_002D4417_002D44e3_002D897e_002D415bffc5c2c1_003EStringMarshalling StringMarshalling { get; set; }

	public Type StringMarshallingCustomType { get; set; }

	public bool SetLastError { get; set; }

	public _003C3ff64367_002D4417_002D44e3_002D897e_002D415bffc5c2c1_003ELibraryImportAttribute(string libraryName)
	{
		LibraryName = libraryName;
	}
}
