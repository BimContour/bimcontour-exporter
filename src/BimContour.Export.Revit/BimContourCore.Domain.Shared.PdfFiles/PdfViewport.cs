using System.Collections.Generic;

namespace BimContourCore.Domain.Shared.PdfFiles;

internal class PdfViewport
{
	public int Scale { get; set; }

	public string Name { get; set; }

	public RotateMatrix RotateMatrix { get; set; }

	public ViewportType Type { get; set; }

	public List<PointForMatching> PointsForMatching { get; set; }

	public PdfViewport()
	{
	}

	public PdfViewport(string name, int scale, ViewportType type, List<PointForMatching> pointsForMatching, RotateMatrix rotateMatrix)
	{
		Name = name;
		Scale = scale;
		Type = type;
		PointsForMatching = pointsForMatching;
		RotateMatrix = rotateMatrix;
	}
}
