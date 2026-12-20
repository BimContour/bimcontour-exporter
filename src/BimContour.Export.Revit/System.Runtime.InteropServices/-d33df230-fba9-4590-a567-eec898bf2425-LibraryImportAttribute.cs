namespace System.Runtime.InteropServices;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = false)]
internal sealed class _003Cd33df230_002Dfba9_002D4590_002Da567_002Deec898bf2425_003ELibraryImportAttribute : Attribute
{
	public string LibraryName { get; }

	public string EntryPoint { get; set; }

	public _003Cd33df230_002Dfba9_002D4590_002Da567_002Deec898bf2425_003EStringMarshalling StringMarshalling { get; set; }

	public Type StringMarshallingCustomType { get; set; }

	public bool SetLastError { get; set; }

	public _003Cd33df230_002Dfba9_002D4590_002Da567_002Deec898bf2425_003ELibraryImportAttribute(string libraryName)
	{
		LibraryName = libraryName;
	}
}
