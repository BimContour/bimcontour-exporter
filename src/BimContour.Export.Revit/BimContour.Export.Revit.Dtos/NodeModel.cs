using System;
using System.Collections.ObjectModel;
using System.Windows;
using Newtonsoft.Json;

namespace BimContour.Export.Revit.Dtos;

public abstract class NodeModel : TreeModel
{
	private Visibility _visibility;

	private bool _isVisible = true;

	public Guid Id { get; set; }

	public Guid CompanyId { get; set; }

	[JsonIgnore]
	public abstract string Tag { get; set; }

	public virtual bool IsEmpty { get; set; }

	[JsonIgnore]
	public bool IsTwig => false;

	[JsonIgnore]
	public bool IsRoot => false;

	[JsonIgnore]
	public abstract ObservableCollection<NodeModel> Childs { get; }

	public Visibility Visibility
	{
		get
		{
			return _visibility;
		}
		set
		{
			_visibility = value;
			OnPropertyChanged("Visibility");
		}
	}

	public bool IsVisible
	{
		get
		{
			return _isVisible;
		}
		set
		{
			_isVisible = value;
			if (_isVisible)
			{
				Visibility = Visibility.Visible;
			}
			else
			{
				Visibility = Visibility.Collapsed;
			}
		}
	}
}
