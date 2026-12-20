using System.Windows;
using System.Windows.Controls;

namespace BimContour.Export.Revit.Models.Tree;

public class RowExpander : Control
{
	static RowExpander()
	{
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(RowExpander), new FrameworkPropertyMetadata(typeof(RowExpander)));
	}
}
