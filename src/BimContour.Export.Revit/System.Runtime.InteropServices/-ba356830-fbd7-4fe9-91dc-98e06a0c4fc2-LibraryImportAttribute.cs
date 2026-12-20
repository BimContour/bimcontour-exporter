namespace System.Runtime.InteropServices;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = false)]
internal sealed class _003Cba356830_002Dfbd7_002D4fe9_002D91dc_002D98e06a0c4fc2_003ELibraryImportAttribute : Attribute
{
	public string LibraryName { get; }

	public string? EntryPoint { get; set; }

	public _003Cba356830_002Dfbd7_002D4fe9_002D91dc_002D98e06a0c4fc2_003EStringMarshalling StringMarshalling { get; set; }

	public Type? StringMarshallingCustomType { get; set; }

	public bool SetLastError { get; set; }

	public _003Cba356830_002Dfbd7_002D4fe9_002D91dc_002D98e06a0c4fc2_003ELibraryImportAttribute(string libraryName)
	{
		LibraryName = libraryName;
	}
}
