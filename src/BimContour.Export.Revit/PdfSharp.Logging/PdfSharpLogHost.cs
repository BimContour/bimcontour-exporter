using Microsoft.Extensions.Logging;

namespace PdfSharp.Logging;

internal static class PdfSharpLogHost
{
	private static ILogger? _documentProcessingLogger;

	private static ILogger? _imageProcessingLogger;

	private static ILogger? _fontManagementLogger;

	private static ILogger? _pdfReadingLogger;

	private static ILoggerFactory? _factory;

	public static ILogger Logger => LogHost.Logger;

	public static ILogger DocumentProcessingLogger
	{
		get
		{
			CheckFactoryHasChanged();
			return _documentProcessingLogger ?? (_documentProcessingLogger = LogHost.CreateLogger("Document processing"));
		}
	}

	public static ILogger ImageProcessingLogger
	{
		get
		{
			CheckFactoryHasChanged();
			return _imageProcessingLogger ?? (_imageProcessingLogger = LogHost.CreateLogger("Image processing"));
		}
	}

	public static ILogger FontManagementLogger
	{
		get
		{
			CheckFactoryHasChanged();
			return _fontManagementLogger ?? (_fontManagementLogger = LogHost.CreateLogger("Font management"));
		}
	}

	public static ILogger PdfReadingLogger
	{
		get
		{
			CheckFactoryHasChanged();
			return _pdfReadingLogger ?? (_pdfReadingLogger = LogHost.CreateLogger("PDF reading"));
		}
	}

	private static void CheckFactoryHasChanged()
	{
		if (_factory != LogHost.Factory)
		{
			ResetLogging();
			_factory = LogHost.Factory;
		}
	}

	internal static void ResetLogging()
	{
		_factory = null;
		_documentProcessingLogger = null;
		_imageProcessingLogger = null;
		_fontManagementLogger = null;
		_pdfReadingLogger = null;
	}
}
