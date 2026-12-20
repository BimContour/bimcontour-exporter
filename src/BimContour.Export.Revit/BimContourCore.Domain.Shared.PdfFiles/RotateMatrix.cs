namespace BimContourCore.Domain.Shared.PdfFiles;

internal class RotateMatrix
{
	public Vector3 RightDirection { get; set; }

	public Vector3 UpDirection { get; set; }

	public Vector3 ViewDirection { get; set; }

	public RotateMatrix()
	{
	}

	public RotateMatrix(Vector3 right, Vector3 up, Vector3 view)
	{
		RightDirection = right;
		UpDirection = up;
		ViewDirection = view;
	}
}
