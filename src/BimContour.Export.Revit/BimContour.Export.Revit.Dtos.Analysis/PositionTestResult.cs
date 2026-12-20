using System.Collections.Generic;
using System.Linq;

namespace BimContour.Export.Revit.Dtos.Analysis;

public class PositionTestResult
{
	public string Name { get; set; }

	public int SucceededCount { get; set; }

	public int FailedCount { get; set; }

	public PositionTestResult(List<PositionTestResult> positionTestResults)
	{
		Name = positionTestResults.First().Name;
		SucceededCount = positionTestResults.Sum((PositionTestResult x) => x.SucceededCount);
		FailedCount = positionTestResults.Sum((PositionTestResult x) => x.FailedCount);
	}

	public PositionTestResult()
	{
	}

	public PositionTestResult(PositionTestResult positionTestResults)
	{
		Name = positionTestResults.Name;
		SucceededCount = positionTestResults.SucceededCount;
		FailedCount = positionTestResults.FailedCount;
	}

	public double GetSucceededPercent()
	{
		return (double)(SucceededCount * 100) / (double)(SucceededCount + FailedCount);
	}

	public bool IsMatch(PositionTestResult positionTestResult1, PositionTestResult positionTestResult2)
	{
		if (positionTestResult1 != null && positionTestResult2 != null && positionTestResult1.Name == positionTestResult2.Name && positionTestResult1.SucceededCount == positionTestResult2.SucceededCount && positionTestResult1.FailedCount == positionTestResult2.FailedCount)
		{
			return true;
		}
		return false;
	}
}
