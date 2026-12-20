using System;
using System.Text;
using BimContour.Export.Domain.Companies;

namespace BimContour.Export.Revit.Models;

public class ModelExportResult
{
	public string ModelName { get; set; }

	public ExportStatus ExportStatus { get; set; }

	public int ElementsCount { get; set; }

	public int SheetsExported { get; set; }

	public int SheetsFailed { get; set; }

	public Exception? Exception { get; set; }

	public TimeSpan ExportDuration { get; set; }

	public string ToLogString(CompanyDto? company)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("Статус: " + ExportStatus.ToRusString() + ";");
		stringBuilder.AppendLine("Модель: " + ModelName + ";");
		if (company != null)
		{
			stringBuilder.AppendLine("Компания: " + company.Name + ";");
			stringBuilder.AppendLine($"Id компании: {company.Id};");
		}
		if (Exception != null)
		{
			stringBuilder.AppendLine("Ошибка: " + Exception.Message + ";");
		}
		else
		{
			stringBuilder.AppendLine($"Элементов: {ElementsCount};");
			if (SheetsExported > 0 || SheetsFailed > 0)
			{
				stringBuilder.AppendLine($"Листов PDF: {SheetsExported}; ошибок листов: {SheetsFailed};");
			}
			stringBuilder.AppendLine($"Время обработки:{ExportDuration:hh\\:mm\\:ss};");
		}
		return stringBuilder.ToString();
	}
}
