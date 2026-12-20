using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows;
using BimContour.Export.Revit.Dtos.Analysis;

namespace BimContour.Export.Revit.Models.AnalysisTree;

public class TreeItem : ModelBase
{
	private readonly ObservableCollection<TreeItem> _children = new ObservableCollection<TreeItem>();

	private Visibility _visibility;

	private bool _isVisible = true;

	public ObservableCollection<TreeItem> Children => _children;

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

	public string Name { get; private set; }

	public List<string> ToolTip { get; set; } = new List<string>();

	public string Tag { get; protected set; } = string.Empty;

	public TreeItem(string name)
	{
		Name = name;
	}

	protected List<string> GetFailedTestNames(Dictionary<string, PositionTestResult> positionTestResultsDict)
	{
		List<string> list = new List<string>();
		foreach (KeyValuePair<string, PositionTestResult> item in positionTestResultsDict)
		{
			if (item.Value.FailedCount != 0)
			{
				list.Add(item.Key);
			}
		}
		return list;
	}
}
