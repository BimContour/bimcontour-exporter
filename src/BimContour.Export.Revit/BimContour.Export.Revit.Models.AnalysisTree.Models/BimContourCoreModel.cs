namespace BimContour.Export.Revit.Models.AnalysisTree.Models;

public class BimContourCoreModel
{
	public static readonly string TITLE_IF_MODEL_NOT_SELECTED = "Модель не задана";

	public string Name { get; set; }

	public int IndexBimContourCoreModelInUnionAnalysis { get; set; }

	public BimContourCoreModel(string name, int index)
	{
		Name = name;
		IndexBimContourCoreModelInUnionAnalysis = index;
	}

	public BimContourCoreModel()
	{
		Name = TITLE_IF_MODEL_NOT_SELECTED;
		IndexBimContourCoreModelInUnionAnalysis = -1;
	}
}
