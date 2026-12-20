namespace System.Runtime.InteropServices;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = false)]
internal sealed class _003Cb31907d0_002D9be7_002D4d10_002Db6a3_002D6eeb22f33a85_003ELibraryImportAttribute : Attribute
{
	public string LibraryName { get; }

	public string? EntryPoint { get; set; }

	public _003Cb31907d0_002D9be7_002D4d10_002Db6a3_002D6eeb22f33a85_003EStringMarshalling StringMarshalling { get; set; }

	public Type? StringMarshallingCustomType { get; set; }

	public bool SetLastError { get; set; }

	public _003Cb31907d0_002D9be7_002D4d10_002Db6a3_002D6eeb22f33a85_003ELibraryImportAttribute(string libraryName)
	{
		LibraryName = libraryName;
	}
}
