using System;
using System.Collections.ObjectModel;
using BimContour.Export.Revit.Dtos.Analysis;

namespace BimContour.Export.Revit.Dtos.Models;

public class BaseModel
{
	public Guid Id { get; set; }

	public string Name { get; set; }

	public ObservableCollection<BtcAnalysisResultDto> AnalysisResults { get; set; }
}
