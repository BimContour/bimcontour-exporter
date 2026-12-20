using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace BimContour.Revit.BiExport.Controls;

/// <summary>
///     Fluent title bar of the exporter window: plugin icon and name plus the «Инструкция»
///     button, matching the BimContour plugin window template.
/// </summary>
public partial class PluginTitleBar : UserControl
{
    public static readonly DependencyProperty TitleProperty = DependencyProperty.Register(
        nameof(Title), typeof(string), typeof(PluginTitleBar), new PropertyMetadata(string.Empty));

    public static readonly DependencyProperty IconSourceProperty = DependencyProperty.Register(
        nameof(IconSource), typeof(ImageSource), typeof(PluginTitleBar), new PropertyMetadata(null));

    public static readonly DependencyProperty InstructionIconSourceProperty = DependencyProperty.Register(
        nameof(InstructionIconSource), typeof(ImageSource), typeof(PluginTitleBar), new PropertyMetadata(null));

    public static readonly DependencyProperty InstructionCommandProperty = DependencyProperty.Register(
        nameof(InstructionCommand), typeof(ICommand), typeof(PluginTitleBar), new PropertyMetadata(null));

    public PluginTitleBar()
    {
        InitializeComponent();
    }

    public string Title
    {
        get => (string)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public ImageSource? IconSource
    {
        get => (ImageSource?)GetValue(IconSourceProperty);
        set => SetValue(IconSourceProperty, value);
    }

    public ImageSource? InstructionIconSource
    {
        get => (ImageSource?)GetValue(InstructionIconSourceProperty);
        set => SetValue(InstructionIconSourceProperty, value);
    }

    public ICommand? InstructionCommand
    {
        get => (ICommand?)GetValue(InstructionCommandProperty);
        set => SetValue(InstructionCommandProperty, value);
    }
}
