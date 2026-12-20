namespace PdfSharp;

internal enum FeatureNotAvailableBehavior
{
	SilentlyIgnore,
	LogInformation,
	LogWarning,
	LogError,
	ThrowException
}
