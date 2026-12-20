using System;
using System.Collections.Generic;
using BimContour.Domain.Shared.Analysis;

namespace BimContour.Value.Domain.Shared.Analysis;

internal interface IBtvAnalysisResult : IAnalysisResult
{
	double TotalCost { get; set; }

	List<PositionUnit> PositionUnits { get; set; }

	Guid ExportMocXmlId { get; set; }
}
