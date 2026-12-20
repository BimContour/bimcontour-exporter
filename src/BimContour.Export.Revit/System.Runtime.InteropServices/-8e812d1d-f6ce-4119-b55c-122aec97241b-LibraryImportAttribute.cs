namespace System.Runtime.InteropServices;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = false)]
internal sealed class _003C8e812d1d_002Df6ce_002D4119_002Db55c_002D122aec97241b_003ELibraryImportAttribute : Attribute
{
	public string LibraryName { get; }

	public string EntryPoint { get; set; }

	public _003C8e812d1d_002Df6ce_002D4119_002Db55c_002D122aec97241b_003EStringMarshalling StringMarshalling { get; set; }

	public Type StringMarshallingCustomType { get; set; }

	public bool SetLastError { get; set; }

	public _003C8e812d1d_002Df6ce_002D4119_002Db55c_002D122aec97241b_003ELibraryImportAttribute(string libraryName)
	{
		LibraryName = libraryName;
	}
}
