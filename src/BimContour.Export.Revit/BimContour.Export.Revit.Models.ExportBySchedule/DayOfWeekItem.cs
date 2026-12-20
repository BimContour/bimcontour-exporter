using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using Newtonsoft.Json;

namespace BimContour.Export.Revit.Models.ExportBySchedule;

public class DayOfWeekItem : ObservableObject
{
	[ObservableProperty]
	private bool isSelected;

	public DayOfWeek DayOfWeek { get; set; }

	public string LongName { get; set; }

	public string ShortName { get; set; }

	[JsonIgnore]
	public Action<DayOfWeek, bool> OnSelectionChanged { get; set; }

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public bool IsSelected
	{
		get
		{
			return isSelected;
		}
		set
		{
			if (!EqualityComparer<bool>.Default.Equals(isSelected, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.IsSelected);
				isSelected = value;
				OnIsSelectedChanged(value);
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.IsSelected);
			}
		}
	}

	public DayOfWeekItem(DayOfWeek dayOfWeek, string longName, string shortName, bool isSelected, Action<DayOfWeek, bool> onSelectionChanged)
	{
		DayOfWeek = dayOfWeek;
		LongName = longName;
		ShortName = shortName;
		IsSelected = isSelected;
		OnSelectionChanged = onSelectionChanged;
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	private void OnIsSelectedChanged(bool value)
	{
		OnSelectionChanged?.Invoke(DayOfWeek, value);
	}
}
