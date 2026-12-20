namespace BimContour.Value.Domain.Shared.Projects;

internal class StaticPosition
{
	public string StrValue { get; set; }

	public int StartRow { get; set; }

	public int StartCol { get; set; }

	public int EndRow { get; set; }

	public int EndCol { get; set; }

	public StaticPosition()
	{
	}

	public StaticPosition(int col, int row, string strValue)
	{
		StartRow = row;
		StartCol = col;
		StrValue = strValue;
	}
}
