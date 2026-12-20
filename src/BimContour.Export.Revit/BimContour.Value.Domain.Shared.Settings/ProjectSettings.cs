namespace BimContour.Value.Domain.Shared.Settings;

internal class ProjectSettings
{
	public ExcelValuelExport ExcelValueExport { get; set; }

	public ProjectSettings()
	{
		ExcelValueExport = new ExcelValuelExport();
	}
}
