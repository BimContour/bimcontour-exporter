using System;

namespace BimContour.Export.Revit.Dtos;

public class MetaModelCreateResponse
{
	public Guid MetaModelId { get; set; }

	public Guid MetaModelVersionId { get; set; }
}
