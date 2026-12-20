namespace BimContour.Export.Revit.Models.AnalysisTree.MatrixCollision;

internal class CollisionMatrixRootTreeItem : TreeItem
{
	public CollisionMatrixRootTreeItem(string name)
		: base(name)
	{
		Tag = "root";
	}
}
