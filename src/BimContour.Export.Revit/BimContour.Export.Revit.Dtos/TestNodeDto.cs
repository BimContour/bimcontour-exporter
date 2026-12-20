using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using BimContour.Export.Revit.Dtos.Analysis;

namespace BimContour.Export.Revit.Dtos;

public class TestNodeDto : NodeModel
{
	public int PositionsCount { get; set; }

	public int AllPositionsCount { get; set; }

	public int AllElementsCount { get; set; }

	public bool IsAllPassed { get; set; }

	public int MappedPositionsCount { get; set; }

	public int UnmappedPositionsCount { get; set; }

	public override bool IsEmpty => MappedPositionsCount == 0;

	public Dictionary<string, PositionTestResult> PositionTestResults { get; set; }

	public override string Name { get; set; }

	public override string Tag { get; set; } = "node";

	public override ObservableCollection<NodeModel> Childs { get; }

	public virtual string AllCompleteCountDisplay => "0";

	public virtual string NotAllCompleteCountDisplay => "0";

	public virtual string AllUnmappedDisplay => "0";

	public double MappedPercent
	{
		get
		{
			if (MappedPositionsCount == 0 && UnmappedPositionsCount == 0)
			{
				return 0.0;
			}
			return Math.Round((double)MappedPositionsCount * 100.0 / (double)(MappedPositionsCount + UnmappedPositionsCount), MidpointRounding.AwayFromZero);
		}
	}

	public double UnmappedPercent
	{
		get
		{
			if (MappedPositionsCount == 0 && UnmappedPositionsCount == 0)
			{
				return 0.0;
			}
			return Math.Round((double)UnmappedPositionsCount * 100.0 / (double)(MappedPositionsCount + UnmappedPositionsCount), MidpointRounding.AwayFromZero);
		}
	}

	public string MappedDisplay
	{
		get
		{
			if (MappedPositionsCount != 0)
			{
				return $"{MappedPositionsCount}*";
			}
			return "0";
		}
	}

	public string UnmappedDisplay
	{
		get
		{
			if (UnmappedPositionsCount != 0)
			{
				return $"{UnmappedPositionsCount}*";
			}
			return "0";
		}
	}

	public string UnmappedPositionsDisplay => $"{UnmappedPositionsCount}*";

	public TestNodeDto()
	{
	}

	public TestNodeDto(TestNodeDto node)
	{
		PositionsCount = node.PositionsCount;
		Name = node.Name;
		Id = node.Id;
	}
}
