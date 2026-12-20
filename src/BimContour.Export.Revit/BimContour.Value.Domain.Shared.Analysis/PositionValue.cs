using System.Collections.Generic;
using System.Linq;

namespace BimContour.Value.Domain.Shared.Analysis;

internal class PositionValue
{
	public int RoundingDegree { get; set; }

	public double Price { get; set; }

	public string Type { get; set; }

	public string Unit { get; set; }

	public double Value { get; set; }

	public double CurrencyRate { get; set; } = 1.0;

	public string CurrencyCharCode { get; set; }

	public bool IsActive { get; set; }

	public PositionValue(PositionValue basePosValue, double value)
	{
		Price = basePosValue.Price;
		Type = basePosValue.Type;
		Unit = basePosValue.Unit;
		CurrencyRate = basePosValue.CurrencyRate;
		CurrencyCharCode = basePosValue.CurrencyCharCode;
		Value = value;
	}

	public PositionValue(List<PositionValue> positionValues)
	{
		Price = positionValues.First().Price;
		Type = positionValues.First().Type;
		Unit = positionValues.First().Unit;
		CurrencyCharCode = positionValues.First().CurrencyCharCode;
		CurrencyRate = positionValues.First().CurrencyRate;
		Value = positionValues.Sum((PositionValue x) => x.Value);
	}

	public PositionValue()
	{
	}
}
