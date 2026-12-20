using System;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using MahApps.Metro.Controls;
using MahApps.Metro.ValueBoxes;
using Microsoft.Xaml.Behaviors;

namespace MahApps.Metro.Behaviors;

internal class PasswordBoxBindingBehavior : Behavior<PasswordBox>
{
	public static readonly DependencyProperty PasswordProperty = DependencyProperty.RegisterAttached("Password", typeof(string), typeof(PasswordBoxBindingBehavior), new FrameworkPropertyMetadata(string.Empty, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnPasswordPropertyChanged));

	private static readonly DependencyProperty IsChangingProperty = DependencyProperty.RegisterAttached("IsChanging", typeof(bool), typeof(PasswordBoxBindingBehavior), new UIPropertyMetadata(BooleanBoxes.FalseBox));

	private static readonly DependencyProperty SelectionProperty = DependencyProperty.RegisterAttached("Selection", typeof(TextSelection), typeof(PasswordBoxBindingBehavior), new UIPropertyMetadata((object)null));

	private static readonly DependencyProperty RevealedPasswordTextBoxProperty = DependencyProperty.RegisterAttached("RevealedPasswordTextBox", typeof(TextBox), typeof(PasswordBoxBindingBehavior), new UIPropertyMetadata((object)null));

	[Category("MahApps.Metro")]
	public static string GetPassword(DependencyObject dpo)
	{
		return (string)dpo.GetValue(PasswordProperty);
	}

	public static void SetPassword(DependencyObject dpo, string value)
	{
		dpo.SetValue(PasswordProperty, value);
	}

	private static void OnPasswordPropertyChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
	{
		if (sender is PasswordBox passwordBox)
		{
			passwordBox.PasswordChanged -= PasswordBoxPasswordChanged;
			if (!GetIsChanging(passwordBox))
			{
				passwordBox.Password = (string)e.NewValue;
			}
			passwordBox.PasswordChanged += PasswordBoxPasswordChanged;
		}
	}

	private static void PasswordBoxPasswordChanged(object sender, RoutedEventArgs e)
	{
		PasswordBox passwordBox = (PasswordBox)sender;
		SetIsChanging(passwordBox, value: true);
		SetPassword(passwordBox, passwordBox.Password);
		SetIsChanging(passwordBox, value: false);
	}

	private static void SetRevealedPasswordCaretIndex(PasswordBox passwordBox)
	{
		TextBox revealedPasswordTextBox = GetRevealedPasswordTextBox(passwordBox);
		if (revealedPasswordTextBox != null)
		{
			int passwordBoxCaretPosition = GetPasswordBoxCaretPosition(passwordBox);
			revealedPasswordTextBox.CaretIndex = passwordBoxCaretPosition;
		}
	}

	private static int GetPasswordBoxCaretPosition(PasswordBox passwordBox)
	{
		TextSelection selection = GetSelection(passwordBox);
		object obj = (selection?.GetType().GetInterfaces().FirstOrDefault((Type i) => i.Name == "ITextRange"))?.GetProperty("Start")?.GetGetMethod()?.Invoke(selection, null);
		return (obj?.GetType().GetProperty("Offset", BindingFlags.Instance | BindingFlags.NonPublic)?.GetValue(obj, null) as int?) ?? 0;
	}

	protected override void OnAttached()
	{
		base.OnAttached();
		AssociatedObject.PasswordChanged += PasswordBoxPasswordChanged;
		AssociatedObject.Loaded += PasswordBoxLoaded;
		TextSelection selection = GetSelection(AssociatedObject);
		if (selection != null)
		{
			selection.Changed += PasswordBoxSelectionChanged;
		}
	}

	private void PasswordBoxLoaded(object sender, RoutedEventArgs e)
	{
		SetPassword(AssociatedObject, AssociatedObject.Password);
		TextBox textBox = AssociatedObject.FindChild<TextBox>("RevealedPassword");
		if (textBox == null)
		{
			return;
		}
		TextSelection selection = GetSelection(AssociatedObject);
		if (selection == null)
		{
			selection = AssociatedObject.GetType().GetProperty("Selection", BindingFlags.Instance | BindingFlags.NonPublic)?.GetValue(AssociatedObject, null) as TextSelection;
			SetSelection(AssociatedObject, selection);
			if (selection != null)
			{
				SetRevealedPasswordTextBox(AssociatedObject, textBox);
				SetRevealedPasswordCaretIndex(AssociatedObject);
				selection.Changed += PasswordBoxSelectionChanged;
			}
		}
	}

	private void PasswordBoxSelectionChanged(object sender, EventArgs e)
	{
		SetRevealedPasswordCaretIndex(AssociatedObject);
	}

	protected override void OnDetaching()
	{
		if (AssociatedObject != null)
		{
			TextSelection selection = GetSelection(AssociatedObject);
			if (selection != null)
			{
				selection.Changed -= PasswordBoxSelectionChanged;
			}
			AssociatedObject.Loaded -= PasswordBoxLoaded;
			AssociatedObject.PasswordChanged -= PasswordBoxPasswordChanged;
		}
		base.OnDetaching();
	}

	private static bool GetIsChanging(UIElement element)
	{
		return (bool)element.GetValue(IsChangingProperty);
	}

	private static void SetIsChanging(UIElement element, bool value)
	{
		element.SetValue(IsChangingProperty, BooleanBoxes.Box(value));
	}

	private static TextSelection GetSelection(DependencyObject obj)
	{
		return (TextSelection)obj.GetValue(SelectionProperty);
	}

	private static void SetSelection(DependencyObject obj, TextSelection value)
	{
		obj.SetValue(SelectionProperty, value);
	}

	private static TextBox GetRevealedPasswordTextBox(DependencyObject obj)
	{
		return (TextBox)obj.GetValue(RevealedPasswordTextBoxProperty);
	}

	private static void SetRevealedPasswordTextBox(DependencyObject obj, TextBox value)
	{
		obj.SetValue(RevealedPasswordTextBoxProperty, value);
	}
}
