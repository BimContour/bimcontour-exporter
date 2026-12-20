namespace System.Runtime.InteropServices;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = false)]
internal sealed class _003Caa0ea16a_002Da1bf_002D4330_002D9fc4_002D98a847ece838_003ELibraryImportAttribute : Attribute
{
	public string LibraryName { get; }

	public string EntryPoint { get; set; }

	public _003Caa0ea16a_002Da1bf_002D4330_002D9fc4_002D98a847ece838_003EStringMarshalling StringMarshalling { get; set; }

	public Type StringMarshallingCustomType { get; set; }

	public bool SetLastError { get; set; }

	public _003Caa0ea16a_002Da1bf_002D4330_002D9fc4_002D98a847ece838_003ELibraryImportAttribute(string libraryName)
	{
		LibraryName = libraryName;
	}
}
