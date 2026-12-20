using System;
using System.Collections.Generic;
using BimContour.Domain.Shared.Analysis;

namespace BimContour.Value.Domain.Shared.Analysis;

internal class CostNode : Node
{
	public Guid Id { get; set; }

	public double ValueCost { get; set; }

	public double TotalCost { get; set; }

	public Dictionary<string, PositionValue> PositionValues { get; set; } = new Dictionary<string, PositionValue>();

	public string Name { get; set; }

	public int PositionsCount { get; set; }

	public int AllPositionsCount { get; set; }

	public int RoundingDegree { get; set; }

	public Dictionary<string, string> LocalVars { get; set; }

	public double FullTotalCost { get; set; }
}
