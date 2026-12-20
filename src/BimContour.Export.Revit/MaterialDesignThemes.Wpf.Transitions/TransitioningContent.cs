using System.Windows;

namespace MaterialDesignThemes.Wpf.Transitions;

internal class TransitioningContent : TransitioningContentBase
{
	public static readonly DependencyProperty RunHintProperty;

	public TransitioningContentRunHint RunHint
	{
		get
		{
			return (TransitioningContentRunHint)GetValue(RunHintProperty);
		}
		set
		{
			SetValue(RunHintProperty, value);
		}
	}

	static TransitioningContent()
	{
		RunHintProperty = DependencyProperty.Register("RunHint", typeof(TransitioningContentRunHint), typeof(TransitioningContent), new PropertyMetadata(TransitioningContentRunHint.All));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(TransitioningContent), new FrameworkPropertyMetadata(typeof(TransitioningContent)));
	}

	public TransitioningContent()
	{
		Loaded += (object sender, RoutedEventArgs args) =>
		{
			Run(TransitioningContentRunHint.Loaded);
		};
		IsVisibleChanged += (object sender, DependencyPropertyChangedEventArgs args) =>
		{
			Run(TransitioningContentRunHint.IsVisibleChanged);
		};
	}

	private void Run(TransitioningContentRunHint requiredHint)
	{
		if ((RunHint & requiredHint) == requiredHint)
		{
			RunOpeningEffects();
		}
	}
}
