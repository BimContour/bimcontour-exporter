namespace System.Runtime.InteropServices;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = false)]
internal sealed class _003Ce4cd5fa3_002D43dd_002D44ac_002Daef9_002D958863ad3236_003ELibraryImportAttribute : Attribute
{
	public string LibraryName { get; }

	public string? EntryPoint { get; set; }

	public _003Ce4cd5fa3_002D43dd_002D44ac_002Daef9_002D958863ad3236_003EStringMarshalling StringMarshalling { get; set; }

	public Type? StringMarshallingCustomType { get; set; }

	public bool SetLastError { get; set; }

	public _003Ce4cd5fa3_002D43dd_002D44ac_002Daef9_002D958863ad3236_003ELibraryImportAttribute(string libraryName)
	{
		LibraryName = libraryName;
	}
}
