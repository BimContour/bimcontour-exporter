namespace System.Runtime.InteropServices;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = false)]
internal sealed class _003C5d5fe6bf_002Dc7c1_002D4a84_002Da071_002Dc3f0d7110960_003ELibraryImportAttribute : Attribute
{
	public string LibraryName { get; }

	public string? EntryPoint { get; set; }

	public _003C5d5fe6bf_002Dc7c1_002D4a84_002Da071_002Dc3f0d7110960_003EStringMarshalling StringMarshalling { get; set; }

	public Type? StringMarshallingCustomType { get; set; }

	public bool SetLastError { get; set; }

	public _003C5d5fe6bf_002Dc7c1_002D4a84_002Da071_002Dc3f0d7110960_003ELibraryImportAttribute(string libraryName)
	{
		LibraryName = libraryName;
	}
}
