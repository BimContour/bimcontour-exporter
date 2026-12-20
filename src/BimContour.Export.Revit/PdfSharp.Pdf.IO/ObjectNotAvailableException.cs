using System;

namespace PdfSharp.Pdf.IO;

internal class ObjectNotAvailableException : PdfReaderException
{
	public ObjectNotAvailableException()
	{
	}

	public ObjectNotAvailableException(string message)
		: base(message)
	{
	}

	public ObjectNotAvailableException(string message, Exception innerException)
		: base(message, innerException)
	{
	}
}
