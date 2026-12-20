namespace System.Runtime.InteropServices;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = false)]
internal sealed class _003Cae57adf4_002D7cdf_002D4b1c_002Db563_002D74a0e3f5f15b_003ELibraryImportAttribute : Attribute
{
	public string LibraryName { get; }

	public string? EntryPoint { get; set; }

	public _003Cae57adf4_002D7cdf_002D4b1c_002Db563_002D74a0e3f5f15b_003EStringMarshalling StringMarshalling { get; set; }

	public Type? StringMarshallingCustomType { get; set; }

	public bool SetLastError { get; set; }

	public _003Cae57adf4_002D7cdf_002D4b1c_002Db563_002D74a0e3f5f15b_003ELibraryImportAttribute(string libraryName)
	{
		LibraryName = libraryName;
	}
}
