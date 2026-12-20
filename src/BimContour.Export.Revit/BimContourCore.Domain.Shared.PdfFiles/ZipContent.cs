using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace BimContourCore.Domain.Shared.PdfFiles;

internal class ZipContent
{
	[Required]
	public string Source { get; set; }

	public Guid? MetaModelId { get; set; }

	public Guid? MetaModelVersionId { get; set; }

	public List<MetaPdf> PdfFiles { get; set; }
}
