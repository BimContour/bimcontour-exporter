using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;

namespace BimContour.Export.Revit.Models.Tree;

public class ObservableCollectionAdv<T> : ObservableCollection<T>
{
	public void RemoveRange(int index, int count)
	{
		CheckReentrancy();
		(Items as List<T>).RemoveRange(index, count);
		OnReset();
	}

	public void InsertRange(int index, IEnumerable<T> collection)
	{
		CheckReentrancy();
		(Items as List<T>).InsertRange(index, collection);
		OnReset();
	}

	private void OnReset()
	{
		OnPropertyChanged("Count");
		OnPropertyChanged("Item[]");
		OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset));
	}

	private void OnPropertyChanged(string propertyName)
	{
		OnPropertyChanged(new PropertyChangedEventArgs(propertyName));
	}
}
