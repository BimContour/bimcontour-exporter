namespace System.Text.Json.Serialization;

internal enum JsonIgnoreCondition
{
	Never,
	Always,
	WhenWritingDefault,
	WhenWritingNull,
	WhenWriting,
	WhenReading
}
