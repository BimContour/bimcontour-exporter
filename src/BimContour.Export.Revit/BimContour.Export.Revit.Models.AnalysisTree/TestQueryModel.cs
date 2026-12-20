using BimContour.Export.Revit.ViewModels;

namespace BimContour.Export.Revit.Models.AnalysisTree;

public class TestQueryModel
{
	private readonly ComplexCheckResultViewModel _viewModel2;

	private readonly AnalysisResultViewModel _viewModel;

	private bool _isChecked = true;

	public string Name { get; private set; }

	public bool IsChecked
	{
		get
		{
			return _isChecked;
		}
		set
		{
			_isChecked = value;
			_viewModel?.OnFilterChanged();
			_viewModel2?.OnFilterChanged();
		}
	}

	public TestQueryModel(AnalysisResultViewModel viewModel, string name)
	{
		_viewModel = viewModel;
		Name = name;
	}

	public TestQueryModel(ComplexCheckResultViewModel viewModel, string name)
	{
		_viewModel2 = viewModel;
		Name = name;
	}
}
