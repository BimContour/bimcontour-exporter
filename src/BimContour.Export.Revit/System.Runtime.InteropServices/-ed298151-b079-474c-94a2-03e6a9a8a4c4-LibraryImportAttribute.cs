namespace System.Runtime.InteropServices;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = false)]
internal sealed class _003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003ELibraryImportAttribute : Attribute
{
	public string LibraryName { get; }

	public string EntryPoint { get; set; }

	public _003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003EStringMarshalling StringMarshalling { get; set; }

	public Type StringMarshallingCustomType { get; set; }

	public bool SetLastError { get; set; }

	public _003Ced298151_002Db079_002D474c_002D94a2_002D03e6a9a8a4c4_003ELibraryImportAttribute(string libraryName)
	{
		LibraryName = libraryName;
	}
}
