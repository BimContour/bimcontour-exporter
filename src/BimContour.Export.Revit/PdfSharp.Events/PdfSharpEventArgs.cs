using System;
using PdfSharp.Pdf;

namespace PdfSharp.Events;

internal abstract class PdfSharpEventArgs(PdfObject source) : EventArgs
{
	public PdfObject Source { get; set; } = source;
}
