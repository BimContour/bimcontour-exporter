namespace PdfSharp.Pdf.IO;

internal enum PdfReaderProblemBehavior
{
	SilentlyIgnore,
	LogInformation,
	LogWarning,
	LogError,
	ThrowException
}
