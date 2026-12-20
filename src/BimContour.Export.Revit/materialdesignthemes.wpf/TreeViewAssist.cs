using System;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

namespace MaterialDesignThemes.Wpf;

internal static class TreeViewAssist
{
	public static readonly DependencyProperty AdditionalTemplateProperty = DependencyProperty.RegisterAttached("AdditionalTemplate", typeof(DataTemplate), typeof(TreeViewAssist), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.Inherits));

	public static readonly DependencyProperty AdditionalTemplateSelectorProperty = DependencyProperty.RegisterAttached("AdditionalTemplateSelector", typeof(DataTemplateSelector), typeof(TreeViewAssist), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.Inherits));

	private static readonly Lazy<DataTemplate> NoAdditionalTemplateProvider = new Lazy<DataTemplate>(CreateEmptyGridDataTemplate);

	public static readonly DataTemplate SuppressAdditionalTemplate = NoAdditionalTemplateProvider.Value;

	public static readonly DependencyProperty ExpanderSizeProperty = DependencyProperty.RegisterAttached("ExpanderSize", typeof(double), typeof(TreeViewAssist), new PropertyMetadata(0.0));

	public static readonly DependencyProperty ShowSelectionProperty = DependencyProperty.RegisterAttached("ShowSelection", typeof(bool), typeof(TreeViewAssist), new PropertyMetadata(true));

	public static readonly DependencyProperty HasNoItemsExpanderVisibilityProperty = DependencyProperty.RegisterAttached("HasNoItemsExpanderVisibility", typeof(Visibility), typeof(TreeViewAssist), new PropertyMetadata(Visibility.Hidden));

	public static void SetAdditionalTemplate(DependencyObject element, DataTemplate value)
	{
		element.SetValue(AdditionalTemplateProperty, value);
	}

	public static DataTemplate GetAdditionalTemplate(DependencyObject element)
	{
		return (DataTemplate)element.GetValue(AdditionalTemplateProperty);
	}

	public static void SetAdditionalTemplateSelector(DependencyObject element, DataTemplateSelector value)
	{
		element.SetValue(AdditionalTemplateSelectorProperty, value);
	}

	public static DataTemplateSelector GetAdditionalTemplateSelector(DependencyObject element)
	{
		return (DataTemplateSelector)element.GetValue(AdditionalTemplateSelectorProperty);
	}

	public static DataTemplate CreateEmptyGridDataTemplate()
	{
		string s = "<DataTemplate><Grid /></DataTemplate>";
		ParserContext parserContext = new ParserContext();
		parserContext.XmlnsDictionary.Add("", "http://schemas.microsoft.com/winfx/2006/xaml/presentation");
		parserContext.XmlnsDictionary.Add("x", "http://schemas.microsoft.com/winfx/2006/xaml");
		using MemoryStream stream = new MemoryStream(Encoding.ASCII.GetBytes(s));
		return (DataTemplate)XamlReader.Load(stream, parserContext);
	}

	public static double GetExpanderSize(DependencyObject element)
	{
		return (double)element.GetValue(ExpanderSizeProperty);
	}

	public static void SetExpanderSize(DependencyObject element, double value)
	{
		element.SetValue(ExpanderSizeProperty, value);
	}

	public static bool GetShowSelection(DependencyObject element)
	{
		return (bool)element.GetValue(ShowSelectionProperty);
	}

	public static void SetShowSelection(DependencyObject element, bool value)
	{
		element.SetValue(ShowSelectionProperty, value);
	}

	public static Visibility GetHasNoItemsExpanderVisibility(DependencyObject element)
	{
		return (Visibility)element.GetValue(HasNoItemsExpanderVisibilityProperty);
	}

	public static void SetHasNoItemsExpanderVisibility(DependencyObject element, Visibility value)
	{
		element.SetValue(HasNoItemsExpanderVisibilityProperty, value);
	}
}
