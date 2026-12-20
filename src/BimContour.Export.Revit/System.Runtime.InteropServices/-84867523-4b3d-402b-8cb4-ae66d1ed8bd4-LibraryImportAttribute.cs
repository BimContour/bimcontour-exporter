namespace System.Runtime.InteropServices;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = false)]
internal sealed class _003C84867523_002D4b3d_002D402b_002D8cb4_002Dae66d1ed8bd4_003ELibraryImportAttribute : Attribute
{
	public string LibraryName { get; }

	public string EntryPoint { get; set; }

	public _003C84867523_002D4b3d_002D402b_002D8cb4_002Dae66d1ed8bd4_003EStringMarshalling StringMarshalling { get; set; }

	public Type StringMarshallingCustomType { get; set; }

	public bool SetLastError { get; set; }

	public _003C84867523_002D4b3d_002D402b_002D8cb4_002Dae66d1ed8bd4_003ELibraryImportAttribute(string libraryName)
	{
		LibraryName = libraryName;
	}
}
