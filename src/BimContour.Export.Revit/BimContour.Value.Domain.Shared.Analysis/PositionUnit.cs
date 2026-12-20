namespace BimContour.Value.Domain.Shared.Analysis;

internal class PositionUnit
{
	public string Type { get; set; }

	public string Unit { get; set; }

	public int RoundingDegree { get; set; }

	public PositionUnit(PositionValue basePosValue)
	{
		Type = basePosValue.Type;
		Unit = basePosValue.Unit;
		RoundingDegree = basePosValue.RoundingDegree;
	}

	public PositionUnit()
	{
	}
}
