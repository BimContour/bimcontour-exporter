namespace System.Runtime.InteropServices;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = false)]
internal sealed class _003Ce74032c8_002D0baa_002D4678_002D9960_002D75806a80a654_003ELibraryImportAttribute : Attribute
{
	public string LibraryName { get; }

	public string EntryPoint { get; set; }

	public _003Ce74032c8_002D0baa_002D4678_002D9960_002D75806a80a654_003EStringMarshalling StringMarshalling { get; set; }

	public Type StringMarshallingCustomType { get; set; }

	public bool SetLastError { get; set; }

	public _003Ce74032c8_002D0baa_002D4678_002D9960_002D75806a80a654_003ELibraryImportAttribute(string libraryName)
	{
		LibraryName = libraryName;
	}
}
