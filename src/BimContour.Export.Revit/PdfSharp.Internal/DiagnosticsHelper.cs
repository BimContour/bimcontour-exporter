using System;
using Microsoft.Extensions.Logging;
using PdfSharp.Logging;

namespace PdfSharp.Internal;

internal static class DiagnosticsHelper
{
	public static void HandleNotImplemented(string message, FeatureNotAvailableBehavior behavior)
	{
		switch (behavior)
		{
		case FeatureNotAvailableBehavior.LogInformation:
			PdfSharpLogHost.Logger.LogInformation(PdfSharpEvent.Placeholder, "Feature not available: {message}", message);
			break;
		case FeatureNotAvailableBehavior.LogWarning:
			PdfSharpLogHost.Logger.LogWarning(51234, "Feature not available: {message}", message);
			break;
		case FeatureNotAvailableBehavior.LogError:
			PdfSharpLogHost.Logger.LogError(51234, "Feature not available: {message}", message);
			break;
		case FeatureNotAvailableBehavior.ThrowException:
			throw new NotSupportedException("Feature not available: " + message);
		default:
			throw new ArgumentOutOfRangeException("message", "Behavior does not exist.");
		case FeatureNotAvailableBehavior.SilentlyIgnore:
			break;
		}
	}

	public static void ThrowNotImplementedException(string message)
	{
		throw new NotImplementedException(message);
	}

	public static void ThrowNotSupportedException(string message)
	{
		throw new NotSupportedException(message);
	}
}
