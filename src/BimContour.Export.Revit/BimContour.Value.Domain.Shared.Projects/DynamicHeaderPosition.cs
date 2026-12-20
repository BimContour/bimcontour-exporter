namespace BimContour.Value.Domain.Shared.Projects;

internal class DynamicHeaderPosition
{
	public string PropertyName { get; set; }

	public int StartRow { get; set; }

	public int StartCol { get; set; }

	public int EndRow { get; set; }

	public int EndCol { get; set; }

	public DynamicHeaderPosition()
	{
	}

	public DynamicHeaderPosition(int col, int row, string propName)
	{
		PropertyName = propName;
		StartRow = row;
		StartCol = col;
	}
}
