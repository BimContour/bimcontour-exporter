namespace System.Runtime.InteropServices;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = false)]
internal sealed class _003C664721e2_002D88b8_002D4e7e_002Da33a_002Dd2f811d5f27b_003ELibraryImportAttribute : Attribute
{
	public string LibraryName { get; }

	public string EntryPoint { get; set; }

	public _003C664721e2_002D88b8_002D4e7e_002Da33a_002Dd2f811d5f27b_003EStringMarshalling StringMarshalling { get; set; }

	public Type StringMarshallingCustomType { get; set; }

	public bool SetLastError { get; set; }

	public _003C664721e2_002D88b8_002D4e7e_002Da33a_002Dd2f811d5f27b_003ELibraryImportAttribute(string libraryName)
	{
		LibraryName = libraryName;
	}
}
