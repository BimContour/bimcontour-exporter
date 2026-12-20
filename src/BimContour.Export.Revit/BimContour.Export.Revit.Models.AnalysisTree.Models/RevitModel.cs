namespace BimContour.Export.Revit.Models.AnalysisTree.Models;

public class RevitModel
{
	public string LinkTypeName { get; set; }

	public string PersonalName { get; set; }

	public bool IsLinkModel { get; set; }

	public string Title { get; set; }

	public string DisplayName
	{
		get
		{
			if (IsLinkModel)
			{
				int num = LinkTypeName.LastIndexOf('.');
				string text = ((num != -1) ? LinkTypeName.Substring(0, num) : LinkTypeName);
				return "Связанная модель: " + text + ", Имя связи: " + PersonalName;
			}
			return "Текущая модель: " + Title;
		}
	}

	public RevitModel(string title)
	{
		Title = title;
		IsLinkModel = false;
	}

	public RevitModel(string personalName, string linkTypeName)
	{
		PersonalName = personalName;
		LinkTypeName = linkTypeName;
		IsLinkModel = true;
	}
}
