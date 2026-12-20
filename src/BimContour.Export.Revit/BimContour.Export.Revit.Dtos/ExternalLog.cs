using System;

namespace BimContour.Export.Revit.Dtos;

public class ExternalLog
{
	public Guid Id { get; set; }

	public string UserEmail { get; set; }

	public string ExceptionMessage { get; set; }

	public string Service { get; set; }

	public Guid CompanyId { get; set; }

	public string AdditionalInfo { get; set; }

	public DateTime Date { get; set; }
}
