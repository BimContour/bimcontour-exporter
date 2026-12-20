using System.ComponentModel;
using BimContour.Export.Revit.Localization;
using BimContour.Export.Revit.ViewModels.ImportCollisions;

namespace BimContour.Export.Revit.Models;

public class ValueItem : INotifyPropertyChanged
{
	private readonly MatrixResultViewModel _viewModel;

	private bool isChecked = true;

	public string Value { get; set; }

	public string DisplayValue
	{
		get
		{
			if (!string.IsNullOrEmpty(Value))
			{
				return Value;
			}
			return (LocalizationManager.Instance.Localize("EmptyAttributeValue") as string) ?? "(пусто)";
		}
	}

	public bool IsChecked
	{
		get
		{
			return isChecked;
		}
		set
		{
			isChecked = value;
			_viewModel?.OnFilterChanged();
			OnPropertyChanged("IsChecked");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public ValueItem(MatrixResultViewModel viewModel, string value)
	{
		Value = value ?? string.Empty;
		_viewModel = viewModel;
	}

	protected virtual void OnPropertyChanged(string propertyName)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}
}
