namespace System.Runtime.InteropServices;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = false)]
internal sealed class _003Cf1adc8ff_002D6032_002D4cd4_002D8375_002Df6dbdb431858_003ELibraryImportAttribute : Attribute
{
	public string LibraryName { get; }

	public string EntryPoint { get; set; }

	public _003Cf1adc8ff_002D6032_002D4cd4_002D8375_002Df6dbdb431858_003EStringMarshalling StringMarshalling { get; set; }

	public Type StringMarshallingCustomType { get; set; }

	public bool SetLastError { get; set; }

	public _003Cf1adc8ff_002D6032_002D4cd4_002D8375_002Df6dbdb431858_003ELibraryImportAttribute(string libraryName)
	{
		LibraryName = libraryName;
	}
}
