using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using BimContour.Export.Domain.Enums;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;

namespace BimContour.Export.Revit.Models.ExportPdf;

public class SheetFilterRule : ObservableObject
{
	[ObservableProperty]
	private string _parameter = string.Empty;

	[ObservableProperty]
	private SheetFilterCondition? _condition;

	[ObservableProperty]
	private string _value = string.Empty;

	public bool IsComplete
	{
		get
		{
			if (!string.IsNullOrWhiteSpace(Parameter))
			{
				return Condition.HasValue;
			}
			return false;
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string Parameter
	{
		get
		{
			return _parameter;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_parameter, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Parameter);
				_parameter = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Parameter);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public SheetFilterCondition? Condition
	{
		get
		{
			return _condition;
		}
		set
		{
			if (!EqualityComparer<SheetFilterCondition?>.Default.Equals(_condition, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Condition);
				_condition = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Condition);
			}
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservablePropertyGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public string Value
	{
		get
		{
			return _value;
		}
		set
		{
			if (!EqualityComparer<string>.Default.Equals(_value, value))
			{
				OnPropertyChanging(__KnownINotifyPropertyChangingArgs.Value);
				_value = value;
				OnPropertyChanged(__KnownINotifyPropertyChangedArgs.Value);
			}
		}
	}

	public SheetFilterRule Clone()
	{
		return new SheetFilterRule
		{
			Parameter = (Parameter ?? string.Empty),
			Condition = Condition,
			Value = (Value ?? string.Empty)
		};
	}

	public static SheetFilterRule CreateEmpty()
	{
		return new SheetFilterRule();
	}
}
