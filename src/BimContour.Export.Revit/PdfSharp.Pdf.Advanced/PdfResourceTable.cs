using System;

namespace PdfSharp.Pdf.Advanced;

internal class PdfResourceTable
{
	protected PdfDocument Owner { get; }

	public PdfResourceTable(PdfDocument owner)
	{
		if (owner == null)
		{
			throw new ArgumentNullException("owner");
		}
		Owner = owner;
	}
}
