namespace PdfSharp.Pdf.Internal;

internal class PdfDiagnostics
{
	private static bool _traceCompressedObjects = true;

	private static bool _traceXrefStreams = true;

	private static bool _traceObjectStreams = true;

	public static bool TraceCompressedObjects
	{
		get
		{
			return _traceCompressedObjects;
		}
		set
		{
			_traceCompressedObjects = value;
		}
	}

	public static bool TraceXrefStreams
	{
		get
		{
			if (_traceXrefStreams)
			{
				return TraceCompressedObjects;
			}
			return false;
		}
		set
		{
			_traceXrefStreams = value;
		}
	}

	public static bool TraceObjectStreams
	{
		get
		{
			if (_traceObjectStreams)
			{
				return TraceCompressedObjects;
			}
			return false;
		}
		set
		{
			_traceObjectStreams = value;
		}
	}
}
