namespace BimContour.Value.Domain.Shared.Projects;

internal class DynamicTableColumnPosition
{
	public int Priority { get; set; }

	public int StartRow { get; set; }

	public int StartCol { get; set; }

	public string PropertyName { get; set; }

	public DynamicTableColumnPosition()
	{
	}

	public DynamicTableColumnPosition(int startRow, int priority, string propValue)
	{
		StartRow = startRow;
		Priority = priority;
		PropertyName = propValue;
	}
}
