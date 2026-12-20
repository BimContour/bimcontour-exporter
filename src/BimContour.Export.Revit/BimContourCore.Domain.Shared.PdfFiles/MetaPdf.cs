using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace BimContourCore.Domain.Shared.PdfFiles;

internal class MetaPdf
{
	[Required]
	public string RevitModelName { get; set; }

	[Required]
	public string Name { get; set; }

	public List<PdfViewport>? ViewPorts { get; set; }
}
