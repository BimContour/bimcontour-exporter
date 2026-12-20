namespace System.Runtime.InteropServices;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = false)]
internal sealed class _003C6a6fd3db_002Dcae4_002D427d_002D846d_002D773a78ce52f7_003ELibraryImportAttribute : Attribute
{
	public string LibraryName { get; }

	public string EntryPoint { get; set; }

	public _003C6a6fd3db_002Dcae4_002D427d_002D846d_002D773a78ce52f7_003EStringMarshalling StringMarshalling { get; set; }

	public Type StringMarshallingCustomType { get; set; }

	public bool SetLastError { get; set; }

	public _003C6a6fd3db_002Dcae4_002D427d_002D846d_002D773a78ce52f7_003ELibraryImportAttribute(string libraryName)
	{
		LibraryName = libraryName;
	}
}
