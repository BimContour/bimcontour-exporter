using BimContour.Export.Revit.ViewModels.ImportCollisions;

namespace BimContour.Export.Revit.Models.Filtres;

public class IntersectionTypeModel
{
	private readonly MatrixResultViewModel _viewModel;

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
			_viewModel?.OnFilterChanged();
		}
	}

	public IntersectionTypeModel(MatrixResultViewModel viewModel, string name)
	{
		_viewModel = viewModel;
		Name = name;
	}
}
