namespace System.Runtime.InteropServices;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = false)]
internal sealed class _003Cdb4730a4_002D3c9c_002D409e_002D92ac_002Db48c07ded52a_003ELibraryImportAttribute : Attribute
{
	public string LibraryName { get; }

	public string? EntryPoint { get; set; }

	public _003Cdb4730a4_002D3c9c_002D409e_002D92ac_002Db48c07ded52a_003EStringMarshalling StringMarshalling { get; set; }

	public Type? StringMarshallingCustomType { get; set; }

	public bool SetLastError { get; set; }

	public _003Cdb4730a4_002D3c9c_002D409e_002D92ac_002Db48c07ded52a_003ELibraryImportAttribute(string libraryName)
	{
		LibraryName = libraryName;
	}
}
