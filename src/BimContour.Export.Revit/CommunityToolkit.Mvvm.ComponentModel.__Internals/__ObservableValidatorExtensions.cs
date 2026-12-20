using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using BimContour.Export.Revit.Dtos.ExportBySchedule;
using BimContour.Export.Revit.Models.ExportBySchedule;
using BimContour.Export.Revit.Services;
using BimContour.Export.Revit.ViewModels.ExportBySchedule;

namespace CommunityToolkit.Mvvm.ComponentModel.__Internals;

[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.ObservableValidatorValidateAllPropertiesGenerator", "8.4.0.0")]
[DebuggerNonUserCode]
[ExcludeFromCodeCoverage]
[EditorBrowsable(EditorBrowsableState.Never)]
[Obsolete("This type is not intended to be used directly by user code")]
internal static class __ObservableValidatorExtensions
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	[Obsolete("This method is not intended to be called directly by user code")]
	public static Action<object> CreateAllPropertiesValidator(Settings _)
	{
		return ValidateAllProperties;
		static void ValidateAllProperties(object obj)
		{
			Settings setting = (Settings)obj;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	[Obsolete("This method is not intended to be called directly by user code")]
	public static Action<object> CreateAllPropertiesValidator(ExportFolder _)
	{
		return ValidateAllProperties;
		static void ValidateAllProperties(object obj)
		{
			ExportFolder exportFolder = (ExportFolder)obj;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	[Obsolete("This method is not intended to be called directly by user code")]
	public static Action<object> CreateAllPropertiesValidator(ExportModel _)
	{
		return ValidateAllProperties;
		static void ValidateAllProperties(object obj)
		{
			ExportModel exportModel = (ExportModel)obj;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	[Obsolete("This method is not intended to be called directly by user code")]
	public static Action<object> CreateAllPropertiesValidator(ExportByScheduleManager _)
	{
		return ValidateAllProperties;
		static void ValidateAllProperties(object obj)
		{
			ExportByScheduleManager exportByScheduleManager = (ExportByScheduleManager)obj;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	[Obsolete("This method is not intended to be called directly by user code")]
	public static Action<object> CreateAllPropertiesValidator(ViewModel _)
	{
		return ValidateAllProperties;
		static void ValidateAllProperties(object obj)
		{
			ViewModel viewModel = (ViewModel)obj;
		}
	}
}
