namespace BimContour.Export.Revit.Models;

public static class ExportStatusExtensions
{
	public static string ToRusString(this ExportStatus status)
	{
		return status switch
		{
			ExportStatus.Success => "Успешно", 
			ExportStatus.Failed => "Ошибка", 
			_ => "Неизвестно", 
		};
	}
}
