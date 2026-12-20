using System.Windows;
using System.Windows.Controls;

namespace BimContour.Export.Revit.Behaviors;

public static class PasswordBoxAttachedBinding
{
	public static readonly DependencyProperty PasswordProperty;

	private static readonly DependencyProperty IsInternalWriteProperty;

	static PasswordBoxAttachedBinding()
	{
		PasswordProperty = DependencyProperty.RegisterAttached("Password", typeof(string), typeof(PasswordBoxAttachedBinding), new FrameworkPropertyMetadata(string.Empty, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnPasswordPropertyChanged));
		IsInternalWriteProperty = DependencyProperty.RegisterAttached("IsInternalWrite", typeof(bool), typeof(PasswordBoxAttachedBinding), new UIPropertyMetadata(BooleanBoxes.FalseBox));
		EventManager.RegisterClassHandler(typeof(PasswordBox), FrameworkElement.LoadedEvent, new RoutedEventHandler(OnPasswordBoxLoaded), handledEventsToo: false);
	}

	public static string GetPassword(DependencyObject d)
	{
		return (string)d.GetValue(PasswordProperty);
	}

	public static void SetPassword(DependencyObject d, string value)
	{
		d.SetValue(PasswordProperty, value ?? string.Empty);
	}

	private static void OnPasswordBoxLoaded(object sender, RoutedEventArgs e)
	{
		if (!(sender is PasswordBox passwordBox) || passwordBox.ReadLocalValue(PasswordProperty) == DependencyProperty.UnsetValue)
		{
			return;
		}
		passwordBox.PasswordChanged -= OnPasswordBoxPasswordChanged;
		if (!(bool)passwordBox.GetValue(IsInternalWriteProperty))
		{
			string password = GetPassword(passwordBox);
			if (!string.IsNullOrEmpty(password) && string.IsNullOrEmpty(passwordBox.Password))
			{
				passwordBox.Password = password;
			}
		}
		passwordBox.PasswordChanged += OnPasswordBoxPasswordChanged;
	}

	private static void OnPasswordPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (d is PasswordBox passwordBox)
		{
			passwordBox.PasswordChanged -= OnPasswordBoxPasswordChanged;
			if (!(bool)passwordBox.GetValue(IsInternalWriteProperty))
			{
				passwordBox.Password = ((string)e.NewValue) ?? string.Empty;
			}
			passwordBox.PasswordChanged += OnPasswordBoxPasswordChanged;
		}
	}

	private static void OnPasswordBoxPasswordChanged(object sender, RoutedEventArgs e)
	{
		PasswordBox passwordBox = (PasswordBox)sender;
		passwordBox.SetValue(IsInternalWriteProperty, BooleanBoxes.TrueBox);
		try
		{
			SetPassword(passwordBox, passwordBox.Password);
		}
		finally
		{
			passwordBox.SetValue(IsInternalWriteProperty, BooleanBoxes.FalseBox);
		}
	}
}
