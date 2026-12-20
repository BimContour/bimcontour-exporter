using BimContour.Export.Revit.ViewModels;

namespace BimContour.Export.Revit.Models;

public class CategoryModel
{
	private readonly AnalysisResultViewModel _viewModel;

	private bool _isChecked = true;

	public string Name { get; }

	public bool IsChecked
	{
		get
		{
			return _isChecked;
		}
		set
		{
			_isChecked = value;
			_viewModel.OnFilterChanged();
		}
	}

	public CategoryModel(AnalysisResultViewModel viewModel, string name)
	{
		_viewModel = viewModel;
		Name = name;
	}
}
