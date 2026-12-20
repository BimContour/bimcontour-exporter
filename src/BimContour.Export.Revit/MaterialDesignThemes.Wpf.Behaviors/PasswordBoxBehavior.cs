using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Microsoft.Xaml.Behaviors;

namespace MaterialDesignThemes.Wpf.Behaviors;

internal class PasswordBoxBehavior : Behavior<PasswordBox>
{
	private void PasswordBoxLoaded(object sender, RoutedEventArgs e)
	{
		PasswordBoxAssist.SetPassword(AssociatedObject, AssociatedObject.Password);
	}

	private void PasswordBoxPreviewGotKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
	{
		if (!PasswordBoxAssist.GetIsPasswordRevealed(AssociatedObject))
		{
			return;
		}
		TextBox textBox = AssociatedObject.FindChild<TextBox>("RevealPasswordTextBox");
		if (textBox != null)
		{
			if (e.OldFocus == textBox && e.NewFocus == AssociatedObject)
			{
				TraversalRequest request = new TraversalRequest(FocusNavigationDirection.Previous);
				AssociatedObject.MoveFocus(request);
				e.Handled = true;
			}
			else if (e.OriginalSource != textBox)
			{
				textBox.Focus();
				e.Handled = true;
			}
		}
	}

	protected override void OnAttached()
	{
		base.OnAttached();
		AssociatedObject.Loaded += PasswordBoxLoaded;
		AssociatedObject.PreviewGotKeyboardFocus += PasswordBoxPreviewGotKeyboardFocus;
	}

	protected override void OnDetaching()
	{
		if (AssociatedObject != null)
		{
			AssociatedObject.Loaded -= PasswordBoxLoaded;
			AssociatedObject.PreviewGotKeyboardFocus -= PasswordBoxPreviewGotKeyboardFocus;
		}
		base.OnDetaching();
	}
}
