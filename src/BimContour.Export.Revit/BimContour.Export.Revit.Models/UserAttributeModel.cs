using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using BimContour.Export.Revit.Utils;
using BimContour.Export.Revit.ViewModels.ImportCollisions;

namespace BimContour.Export.Revit.Models;

public class UserAttributeModel : INotifyPropertyChanged
{
	private ObservableCollection<ValueItem> _values;

	public string Name { get; }

	public ObservableCollection<ValueItem> Values
	{
		get
		{
			return _values;
		}
		set
		{
			_values = value;
			OnPropertyChanged("Values");
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public UserAttributeModel(MatrixResultViewModel viewModel, string name, List<string> values)
	{
		Name = name;
		Values = new ObservableCollection<ValueItem>((from v in values.OrderBy((string v) => v, new NaturalSortStringComparer())
			select new ValueItem(viewModel, v)).ToList());
	}

	protected virtual void OnPropertyChanged(string propertyName)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}
}
