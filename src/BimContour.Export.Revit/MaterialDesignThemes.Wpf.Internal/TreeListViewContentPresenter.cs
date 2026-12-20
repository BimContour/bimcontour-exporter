using System;
using System.Windows;
using System.Windows.Controls;

namespace MaterialDesignThemes.Wpf.Internal;

internal class TreeListViewContentPresenter : ContentPresenter
{
	public DataTemplate? Template { get; private set; }

	public event EventHandler<EventArgs>? TemplateChanged;

	protected override void OnTemplateChanged(DataTemplate oldTemplate, DataTemplate newTemplate)
	{
		Template = newTemplate;
		base.OnTemplateChanged(oldTemplate, newTemplate);
		TemplateChanged?.Invoke(this, EventArgs.Empty);
	}
}
