namespace System.Runtime.InteropServices;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = false)]
internal sealed class _003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003ELibraryImportAttribute : Attribute
{
	public string LibraryName { get; }

	public string? EntryPoint { get; set; }

	public _003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003EStringMarshalling StringMarshalling { get; set; }

	public Type? StringMarshallingCustomType { get; set; }

	public bool SetLastError { get; set; }

	public _003Cd4240a81_002Dc42f_002D47d3_002Db303_002D6e07a720a12a_003ELibraryImportAttribute(string libraryName)
	{
		LibraryName = libraryName;
	}
}
