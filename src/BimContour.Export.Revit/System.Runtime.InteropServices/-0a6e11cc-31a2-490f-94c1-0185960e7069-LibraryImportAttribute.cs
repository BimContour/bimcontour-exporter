namespace System.Runtime.InteropServices;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = false)]
internal sealed class _003C0a6e11cc_002D31a2_002D490f_002D94c1_002D0185960e7069_003ELibraryImportAttribute : Attribute
{
	public string LibraryName { get; }

	public string EntryPoint { get; set; }

	public _003C0a6e11cc_002D31a2_002D490f_002D94c1_002D0185960e7069_003EStringMarshalling StringMarshalling { get; set; }

	public Type StringMarshallingCustomType { get; set; }

	public bool SetLastError { get; set; }

	public _003C0a6e11cc_002D31a2_002D490f_002D94c1_002D0185960e7069_003ELibraryImportAttribute(string libraryName)
	{
		LibraryName = libraryName;
	}
}
