using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace MaterialDesignThemes.Wpf;

internal static class PasswordBoxAssist
{
	public static readonly DependencyProperty PasswordMaskedIconProperty = DependencyProperty.RegisterAttached("PasswordMaskedIcon", typeof(PackIconKind), typeof(PasswordBoxAssist), new FrameworkPropertyMetadata(PackIconKind.EyeOff, FrameworkPropertyMetadataOptions.Inherits));

	public static readonly DependencyProperty PasswordRevealedIconProperty = DependencyProperty.RegisterAttached("PasswordRevealedIcon", typeof(PackIconKind), typeof(PasswordBoxAssist), new FrameworkPropertyMetadata(PackIconKind.Eye, FrameworkPropertyMetadataOptions.Inherits));

	public static readonly DependencyProperty IsPasswordRevealedProperty = DependencyProperty.RegisterAttached("IsPasswordRevealed", typeof(bool), typeof(PasswordBoxAssist), new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.Inherits));

	public static readonly DependencyProperty PasswordProperty = DependencyProperty.RegisterAttached("Password", typeof(string), typeof(PasswordBoxAssist), new FrameworkPropertyMetadata(null, HandlePasswordChanged)
	{
		BindsTwoWayByDefault = true,
		DefaultUpdateSourceTrigger = UpdateSourceTrigger.LostFocus
	});

	private static readonly DependencyProperty IsChangingProperty = DependencyProperty.RegisterAttached("IsChanging", typeof(bool), typeof(PasswordBoxAssist), new UIPropertyMetadata(false));

	internal static readonly DependencyProperty SuppressBindingGuardProperty = DependencyProperty.RegisterAttached("SuppressBindingGuard", typeof(bool), typeof(PasswordBoxAssist), new PropertyMetadata(false));

	public static void SetPasswordMaskedIcon(DependencyObject element, PackIconKind value)
	{
		element.SetValue(PasswordMaskedIconProperty, value);
	}

	public static PackIconKind GetPasswordMaskedIcon(DependencyObject element)
	{
		return (PackIconKind)element.GetValue(PasswordMaskedIconProperty);
	}

	public static void SetPasswordRevealedIcon(DependencyObject element, PackIconKind value)
	{
		element.SetValue(PasswordRevealedIconProperty, value);
	}

	public static PackIconKind GetPasswordRevealedIcon(DependencyObject element)
	{
		return (PackIconKind)element.GetValue(PasswordRevealedIconProperty);
	}

	public static void SetIsPasswordRevealed(DependencyObject element, bool value)
	{
		element.SetValue(IsPasswordRevealedProperty, value);
	}

	public static bool GetIsPasswordRevealed(DependencyObject element)
	{
		return (bool)element.GetValue(IsPasswordRevealedProperty);
	}

	public static void SetPassword(DependencyObject element, string value)
	{
		element.SetValue(PasswordProperty, value);
	}

	public static string GetPassword(DependencyObject element)
	{
		return (string)element.GetValue(PasswordProperty);
	}

	private static void SetIsChanging(UIElement element, bool value)
	{
		element.SetValue(IsChangingProperty, value);
	}

	private static bool GetIsChanging(UIElement element)
	{
		return (bool)element.GetValue(IsChangingProperty);
	}

	internal static void SetSuppressBindingGuard(DependencyObject element, bool value)
	{
		element.SetValue(SuppressBindingGuardProperty, value);
	}

	internal static bool GetSuppressBindingGuard(DependencyObject element)
	{
		return (bool)element.GetValue(SuppressBindingGuardProperty);
	}

	private static void HandlePasswordChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
	{
		if (sender is PasswordBox passwordBox && (GetSuppressBindingGuard(passwordBox) || BindingOperations.GetBindingBase(passwordBox, PasswordProperty) != null))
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
		if (sender is PasswordBox passwordBox)
		{
			SetIsChanging(passwordBox, value: true);
			SetPassword(passwordBox, passwordBox.Password);
			SetIsChanging(passwordBox, value: false);
		}
	}
}
