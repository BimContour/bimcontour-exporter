using System;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using Microsoft.Xaml.Behaviors;

namespace MaterialDesignThemes.Wpf.Behaviors;

internal class PasswordBoxRevealTextBoxBehavior : Behavior<TextBox>
{
	private record struct PasswordBoxSelection(int SelectionStart, int SelectionEnd);

	private static readonly DependencyProperty SelectionProperty;

	internal static readonly DependencyProperty PasswordBoxProperty;

	internal PasswordBox? PasswordBox
	{
		get
		{
			return (PasswordBox)GetValue(PasswordBoxProperty);
		}
		set
		{
			SetValue(PasswordBoxProperty, value);
		}
	}

	private static PropertyInfo SelectionPropertyInfo { get; }

	private static MethodInfo SelectMethodInfo { get; }

	private static MethodInfo GetStartMethodInfo { get; }

	private static MethodInfo GetEndMethodInfo { get; }

	private static PropertyInfo GetOffsetPropertyInfo { get; }

	private static void SetSelection(DependencyObject obj, TextSelection? value)
	{
		obj.SetValue(SelectionProperty, value);
	}

	private static TextSelection? GetSelection(DependencyObject obj)
	{
		return (TextSelection)obj.GetValue(SelectionProperty);
	}

	static PasswordBoxRevealTextBoxBehavior()
	{
		SelectionProperty = DependencyProperty.RegisterAttached("Selection", typeof(TextSelection), typeof(PasswordBoxRevealTextBoxBehavior), new UIPropertyMetadata((object)null));
		PasswordBoxProperty = DependencyProperty.Register("PasswordBox", typeof(PasswordBox), typeof(PasswordBoxRevealTextBoxBehavior), new PropertyMetadata((object)null));
		SelectionPropertyInfo = typeof(PasswordBox).GetProperty("Selection", BindingFlags.Instance | BindingFlags.NonPublic) ?? throw new InvalidOperationException("Did not find 'Selection' property on PasswordBox");
		SelectMethodInfo = typeof(PasswordBox).GetMethod("Select", BindingFlags.Instance | BindingFlags.NonPublic) ?? throw new InvalidOperationException("Did not find 'Select' method on PasswordBox");
		Type type = typeof(PasswordBox).Assembly.GetType("System.Windows.Documents.ITextRange") ?? throw new InvalidOperationException("Failed to find ITextRange");
		GetStartMethodInfo = type.GetProperty("Start")?.GetGetMethod() ?? throw new InvalidOperationException("Failed to find 'Start' property on " + type.FullName);
		GetEndMethodInfo = type.GetProperty("End")?.GetGetMethod() ?? throw new InvalidOperationException("Failed to find 'End' property on " + type.FullName);
		GetOffsetPropertyInfo = (typeof(PasswordBox).Assembly.GetType("System.Windows.Controls.PasswordTextPointer") ?? throw new InvalidOperationException("Failed to find PasswordTextPointer")).GetProperty("Offset", BindingFlags.Instance | BindingFlags.NonPublic) ?? throw new InvalidOperationException("Failed to find 'Offset' property on PasswordTextPointer");
	}

	protected override void OnAttached()
	{
		base.OnAttached();
		AssociatedObject.IsVisibleChanged += AssociatedObjectOnIsVisibleChanged;
		if (PasswordBox != null)
		{
			TextSelection value = SelectionPropertyInfo.GetValue(PasswordBox, null) as TextSelection;
			SetSelection(AssociatedObject, value);
		}
	}

	protected override void OnDetaching()
	{
		base.OnDetaching();
		if (AssociatedObject != null)
		{
			AssociatedObject.ClearValue(SelectionProperty);
			AssociatedObject.IsVisibleChanged -= AssociatedObjectOnIsVisibleChanged;
		}
	}

	private void AssociatedObjectOnIsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		if (AssociatedObject.IsVisible)
		{
			AssociatedObject.SelectionLength = 0;
			PasswordBoxSelection passwordBoxSelection = GetPasswordBoxSelection();
			AssociatedObject.SelectionStart = passwordBoxSelection.SelectionStart;
			AssociatedObject.SelectionLength = passwordBoxSelection.SelectionEnd;
			Keyboard.Focus(AssociatedObject);
		}
		else if (PasswordBox != null)
		{
			SetPasswordBoxSelection(AssociatedObject.SelectionStart, AssociatedObject.SelectionLength);
			Keyboard.Focus(PasswordBox);
		}
	}

	private PasswordBoxSelection GetPasswordBoxSelection()
	{
		TextSelection selection = GetSelection(AssociatedObject);
		object obj = GetStartMethodInfo.Invoke(selection, null);
		object obj2 = GetEndMethodInfo.Invoke(selection, null);
		int? num = GetOffsetPropertyInfo.GetValue(obj, null) as int?;
		int? num2 = GetOffsetPropertyInfo.GetValue(obj2, null) as int?;
		int valueOrDefault = num.GetValueOrDefault();
		int selectionEnd = 0;
		if (num2.HasValue)
		{
			selectionEnd = num2.Value - valueOrDefault;
		}
		return new PasswordBoxSelection(valueOrDefault, selectionEnd);
	}

	private void SetPasswordBoxSelection(int selectionStart, int selectionLength)
	{
		SelectMethodInfo.Invoke(PasswordBox, new object[2] { selectionStart, selectionLength });
	}
}
