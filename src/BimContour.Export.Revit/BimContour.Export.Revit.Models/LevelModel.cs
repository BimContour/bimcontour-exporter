using System;
using System.Collections.Generic;
using Autodesk.Revit.DB;
using BimContour.Export.Revit.Localization;
using BimContour.Export.Revit.ViewModels;
using BimContour.Export.Revit.ViewModels.ImportCollisions;

namespace BimContour.Export.Revit.Models;

public class LevelModel
{
	private readonly AnalysisResultViewModel _viewModel;

	private readonly ComplexCheckResultViewModel _viewModel2;

	private readonly MatrixResultViewModel _viewModel3;

	private bool _isChecked = true;

	public Document Document { get; set; }

	public double Elevation { get; set; }

	public string Name { get; }

	public List<string> ToolTip { get; set; } = new List<string>();

	public int LevelId { get; }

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
			_viewModel2?.OnFilterChanged();
			_viewModel3?.OnFilterChanged();
		}
	}

	public LevelModel(AnalysisResultViewModel viewModel, Level level = null)
	{
		_viewModel = viewModel;
		if (level != null)
		{
			Name = level.Name;
			LevelId = level.Id.IntegerValue;
		}
		else
		{
			Name = LocalizationManager.Instance.Localize("NotLevel") as string;
			LevelId = -1;
		}
	}

	public LevelModel(ComplexCheckResultViewModel viewModel, Level level = null)
	{
		_viewModel2 = viewModel;
		if (level != null)
		{
			Name = level.Name;
			LevelId = level.Id.IntegerValue;
		}
		else
		{
			Name = LocalizationManager.Instance.Localize("NotLevel") as string;
			LevelId = -1;
		}
	}

	public LevelModel(MatrixResultViewModel viewModel, Document document = null, Level level = null)
	{
		_viewModel3 = viewModel;
		if (level != null)
		{
			Name = level.Name;
			LevelId = level.Id.IntegerValue;
			Elevation = level.Elevation;
			Document = document;
			ToolTip.Add(Math.Round(level.Elevation * 304.8, 5).ToString());
			ToolTip.Add(document.Title);
		}
		else
		{
			Name = LocalizationManager.Instance.Localize("NotLevel") as string;
			LevelId = -1;
			Document = null;
		}
	}
}
