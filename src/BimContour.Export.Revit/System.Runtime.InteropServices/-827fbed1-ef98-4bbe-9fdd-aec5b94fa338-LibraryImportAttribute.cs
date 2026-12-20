namespace System.Runtime.InteropServices;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = false)]
internal sealed class _003C827fbed1_002Def98_002D4bbe_002D9fdd_002Daec5b94fa338_003ELibraryImportAttribute : Attribute
{
	public string LibraryName { get; }

	public string EntryPoint { get; set; }

	public _003C827fbed1_002Def98_002D4bbe_002D9fdd_002Daec5b94fa338_003EStringMarshalling StringMarshalling { get; set; }

	public Type StringMarshallingCustomType { get; set; }

	public bool SetLastError { get; set; }

	public _003C827fbed1_002Def98_002D4bbe_002D9fdd_002Daec5b94fa338_003ELibraryImportAttribute(string libraryName)
	{
		LibraryName = libraryName;
	}
}
