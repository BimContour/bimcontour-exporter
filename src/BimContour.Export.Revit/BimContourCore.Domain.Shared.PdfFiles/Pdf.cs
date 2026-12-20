using System.IO;

namespace BimContourCore.Domain.Shared.PdfFiles;

internal class Pdf : MetaPdf
{
	public Stream Data { get; set; }
}
