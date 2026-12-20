using BimContour.Export.Revit.ViewModels.ImportCollisions;

namespace BimContour.Export.Revit.Models.Filtres;

public class CommentModel
{
	private readonly MatrixResultViewModel _viewModel;

	private bool _isChecked = true;

	public string Value { get; }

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

	public CommentModel(MatrixResultViewModel viewModel, string value)
	{
		_viewModel = viewModel;
		Value = value;
	}
}
