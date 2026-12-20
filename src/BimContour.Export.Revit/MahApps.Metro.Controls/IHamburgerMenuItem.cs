namespace MahApps.Metro.Controls;

internal interface IHamburgerMenuItem
{
	string Label { get; set; }

	object ToolTip { get; set; }

	bool IsEnabled { get; set; }
}
