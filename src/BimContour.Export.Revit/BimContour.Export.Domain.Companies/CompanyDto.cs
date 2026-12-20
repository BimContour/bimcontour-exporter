using System;
using BimContour.Domain.Shared.Settings;

namespace BimContour.Export.Domain.Companies;

public class CompanyDto
{
	public Guid Id { get; set; }

	public string Name { get; set; }

	public GlobalSettings GlobalSettings { get; set; } = new GlobalSettings();

	public bool IsImportEnable { get; set; }

	public bool IsPersonal { get; set; }

	public bool IsExportEnable { get; set; }
}
