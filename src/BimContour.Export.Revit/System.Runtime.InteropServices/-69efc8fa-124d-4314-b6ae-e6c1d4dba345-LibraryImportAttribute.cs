namespace System.Runtime.InteropServices;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = false)]
internal sealed class _003C69efc8fa_002D124d_002D4314_002Db6ae_002De6c1d4dba345_003ELibraryImportAttribute : Attribute
{
	public string LibraryName { get; }

	public string? EntryPoint { get; set; }

	public _003C69efc8fa_002D124d_002D4314_002Db6ae_002De6c1d4dba345_003EStringMarshalling StringMarshalling { get; set; }

	public Type? StringMarshallingCustomType { get; set; }

	public bool SetLastError { get; set; }

	public _003C69efc8fa_002D124d_002D4314_002Db6ae_002De6c1d4dba345_003ELibraryImportAttribute(string libraryName)
	{
		LibraryName = libraryName;
	}
}
