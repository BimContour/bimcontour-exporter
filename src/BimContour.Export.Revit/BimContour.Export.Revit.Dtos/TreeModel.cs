using System.Text.Json.Serialization;

namespace BimContour.Export.Revit.Dtos;

public abstract class TreeModel : CloudModel
{
	[JsonIgnore]
	private bool _isSelected;

	[JsonIgnore]
	public bool IsExpanded { get; set; } = true;

	[JsonIgnore]
	public bool IsSelected
	{
		get
		{
			return _isSelected;
		}
		set
		{
			bool isSelected = _isSelected;
			_isSelected = value;
			if (value && !isSelected)
			{
				OnSelected?.Invoke(this);
			}
		}
	}

	public abstract string Name { get; set; }

	public event TreeViewItemSelectedHandler OnSelected;
}
