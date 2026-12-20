using System.Collections.Generic;

namespace BimContour.Export.Revit.Models.ExportBySchedule;

public class SendResultFolder : SendResultItem
{
	public List<SendResultModel> Models { get; set; } = new List<SendResultModel>();

	public SendResultFolder(string path)
	{
		Path = path;
	}

	public SendResultFolder()
	{
	}
}
