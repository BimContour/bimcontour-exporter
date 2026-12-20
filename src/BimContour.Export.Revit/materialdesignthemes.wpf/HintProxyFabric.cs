using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Documents;

namespace MaterialDesignThemes.Wpf;

internal static class HintProxyFabric
{
	private sealed class ComboBoxHintProxy : IHintProxy, IDisposable
	{
		private readonly ComboBox _comboBox;

		private readonly TextChangedEventHandler _comboBoxTextChangedEventHandler;

		public bool IsLoaded => _comboBox.IsLoaded;

		public bool IsVisible => _comboBox.IsVisible;

		public event EventHandler? ContentChanged;

		public event EventHandler? IsVisibleChanged;

		public event EventHandler? Loaded;

		public event EventHandler? FocusedChanged;

		public ComboBoxHintProxy(ComboBox comboBox)
		{
			if (comboBox == null)
			{
				throw new ArgumentNullException("comboBox");
			}
			_comboBox = comboBox;
			_comboBoxTextChangedEventHandler = ComboBoxTextChanged;
			_comboBox.AddHandler(TextBoxBase.TextChangedEvent, _comboBoxTextChangedEventHandler);
			_comboBox.SelectionChanged += ComboBoxSelectionChanged;
			_comboBox.Loaded += ComboBoxLoaded;
			_comboBox.IsVisibleChanged += ComboBoxIsVisibleChanged;
			_comboBox.IsKeyboardFocusWithinChanged += ComboBoxIsKeyboardFocusWithinChanged;
		}

		public bool IsEmpty()
		{
			return string.IsNullOrEmpty(_comboBox.Text);
		}

		public bool IsFocused()
		{
			if (_comboBox.IsEditable)
			{
				return _comboBox.IsKeyboardFocusWithin;
			}
			return false;
		}

		private void ComboBoxSelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			_comboBox.Dispatcher.InvokeAsync(() =>
			{
				ContentChanged?.Invoke(sender, EventArgs.Empty);
			});
		}

		private void ComboBoxIsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
		{
			IsVisibleChanged?.Invoke(sender, EventArgs.Empty);
		}

		private void ComboBoxLoaded(object sender, RoutedEventArgs e)
		{
			Loaded?.Invoke(sender, EventArgs.Empty);
		}

		private void ComboBoxTextChanged(object sender, TextChangedEventArgs e)
		{
			ContentChanged?.Invoke(sender, EventArgs.Empty);
		}

		private void ComboBoxIsKeyboardFocusWithinChanged(object sender, DependencyPropertyChangedEventArgs e)
		{
			FocusedChanged?.Invoke(sender, EventArgs.Empty);
		}

		public void Dispose()
		{
			_comboBox.RemoveHandler(TextBoxBase.TextChangedEvent, _comboBoxTextChangedEventHandler);
			_comboBox.Loaded -= ComboBoxLoaded;
			_comboBox.IsVisibleChanged -= ComboBoxIsVisibleChanged;
			_comboBox.SelectionChanged -= ComboBoxSelectionChanged;
			_comboBox.IsKeyboardFocusWithinChanged -= ComboBoxIsKeyboardFocusWithinChanged;
		}
	}

	private sealed class HintProxyBuilder
	{
		private readonly Func<Control?, bool> _canBuild;

		private readonly Func<Control, IHintProxy> _build;

		public HintProxyBuilder(Func<Control?, bool> canBuild, Func<Control, IHintProxy> build)
		{
			_canBuild = canBuild ?? throw new ArgumentNullException("canBuild");
			_build = build ?? throw new ArgumentNullException("build");
		}

		public bool CanBuild(Control? control)
		{
			return _canBuild(control);
		}

		public IHintProxy? Build(Control control)
		{
			return _build(control);
		}
	}

	private sealed class PasswordBoxHintProxy : IHintProxy, IDisposable
	{
		private readonly PasswordBox _passwordBox;

		public object Content => _passwordBox.Password;

		public bool IsLoaded => _passwordBox.IsLoaded;

		public bool IsVisible => _passwordBox.IsVisible;

		public event EventHandler? ContentChanged;

		public event EventHandler? IsVisibleChanged;

		public event EventHandler? Loaded;

		public event EventHandler? FocusedChanged;

		public bool IsEmpty()
		{
			return string.IsNullOrEmpty(_passwordBox.Password);
		}

		public bool IsFocused()
		{
			return _passwordBox.IsKeyboardFocusWithin;
		}

		public PasswordBoxHintProxy(PasswordBox passwordBox)
		{
			if (passwordBox == null)
			{
				throw new ArgumentNullException("passwordBox");
			}
			_passwordBox = passwordBox;
			_passwordBox.PasswordChanged += PasswordBoxPasswordChanged;
			_passwordBox.Loaded += PasswordBoxLoaded;
			_passwordBox.IsVisibleChanged += PasswordBoxIsVisibleChanged;
			_passwordBox.IsKeyboardFocusWithinChanged += PasswordBoxIsKeyboardFocusedChanged;
		}

		private void PasswordBoxIsKeyboardFocusedChanged(object sender, DependencyPropertyChangedEventArgs e)
		{
			FocusedChanged?.Invoke(this, EventArgs.Empty);
		}

		private void PasswordBoxIsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
		{
			IsVisibleChanged?.Invoke(this, EventArgs.Empty);
		}

		private void PasswordBoxLoaded(object sender, RoutedEventArgs e)
		{
			Loaded?.Invoke(this, EventArgs.Empty);
		}

		private void PasswordBoxPasswordChanged(object sender, RoutedEventArgs e)
		{
			ContentChanged?.Invoke(this, EventArgs.Empty);
		}

		public void Dispose()
		{
			_passwordBox.PasswordChanged -= PasswordBoxPasswordChanged;
			_passwordBox.Loaded -= PasswordBoxLoaded;
			_passwordBox.IsVisibleChanged -= PasswordBoxIsVisibleChanged;
			_passwordBox.IsKeyboardFocusWithinChanged -= PasswordBoxIsKeyboardFocusedChanged;
		}
	}

	private sealed class RichTextBoxHintProxy : IHintProxy, IDisposable
	{
		private readonly RichTextBox _richTextBox;

		public bool IsLoaded => _richTextBox.IsLoaded;

		public bool IsVisible => _richTextBox.IsVisible;

		public event EventHandler? ContentChanged;

		public event EventHandler? IsVisibleChanged;

		public event EventHandler? Loaded;

		public event EventHandler? FocusedChanged;

		public bool IsEmpty()
		{
			TextRange textRange = new TextRange(_richTextBox.Document.ContentStart, _richTextBox.Document.ContentEnd);
			if (!string.IsNullOrEmpty(textRange.Text))
			{
				return textRange.Text == Environment.NewLine;
			}
			return true;
		}

		public bool IsFocused()
		{
			return _richTextBox.IsKeyboardFocused;
		}

		public RichTextBoxHintProxy(RichTextBox textBox)
		{
			_richTextBox = textBox ?? throw new ArgumentNullException("textBox");
			_richTextBox.TextChanged += TextBoxTextChanged;
			_richTextBox.Loaded += TextBoxLoaded;
			_richTextBox.IsVisibleChanged += TextBoxIsVisibleChanged;
			_richTextBox.IsKeyboardFocusedChanged += TextBoxIsKeyboardFocusedChanged;
		}

		private void TextBoxIsKeyboardFocusedChanged(object sender, DependencyPropertyChangedEventArgs e)
		{
			FocusedChanged?.Invoke(sender, EventArgs.Empty);
		}

		private void TextBoxIsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
		{
			IsVisibleChanged?.Invoke(sender, EventArgs.Empty);
		}

		private void TextBoxLoaded(object sender, RoutedEventArgs e)
		{
			Loaded?.Invoke(sender, EventArgs.Empty);
		}

		private void TextBoxTextChanged(object sender, TextChangedEventArgs e)
		{
			ContentChanged?.Invoke(sender, EventArgs.Empty);
		}

		public void Dispose()
		{
			_richTextBox.TextChanged -= TextBoxTextChanged;
			_richTextBox.Loaded -= TextBoxLoaded;
			_richTextBox.IsVisibleChanged -= TextBoxIsVisibleChanged;
			_richTextBox.IsKeyboardFocusedChanged -= TextBoxIsKeyboardFocusedChanged;
		}
	}

	private sealed class TextBoxHintProxy : IHintProxy, IDisposable
	{
		private readonly TextBox _textBox;

		public bool IsLoaded => _textBox.IsLoaded;

		public bool IsVisible => _textBox.IsVisible;

		public event EventHandler? ContentChanged;

		public event EventHandler? IsVisibleChanged;

		public event EventHandler? Loaded;

		public event EventHandler? FocusedChanged;

		public bool IsEmpty()
		{
			return string.IsNullOrEmpty(_textBox.Text);
		}

		public bool IsFocused()
		{
			return _textBox.IsKeyboardFocusWithin;
		}

		public TextBoxHintProxy(TextBox textBox)
		{
			_textBox = textBox ?? throw new ArgumentNullException("textBox");
			_textBox.TextChanged += TextBoxTextChanged;
			_textBox.Loaded += TextBoxLoaded;
			_textBox.IsVisibleChanged += TextBoxIsVisibleChanged;
			_textBox.IsKeyboardFocusWithinChanged += TextBoxIsKeyboardFocusedChanged;
		}

		private void TextBoxIsKeyboardFocusedChanged(object sender, DependencyPropertyChangedEventArgs e)
		{
			FocusedChanged?.Invoke(sender, EventArgs.Empty);
		}

		private void TextBoxIsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
		{
			IsVisibleChanged?.Invoke(sender, EventArgs.Empty);
		}

		private void TextBoxLoaded(object sender, RoutedEventArgs e)
		{
			Loaded?.Invoke(sender, EventArgs.Empty);
		}

		private void TextBoxTextChanged(object sender, TextChangedEventArgs e)
		{
			ContentChanged?.Invoke(sender, EventArgs.Empty);
		}

		public void Dispose()
		{
			_textBox.TextChanged -= TextBoxTextChanged;
			_textBox.Loaded -= TextBoxLoaded;
			_textBox.IsVisibleChanged -= TextBoxIsVisibleChanged;
			_textBox.IsKeyboardFocusWithinChanged -= TextBoxIsKeyboardFocusedChanged;
		}
	}

	private static readonly List<HintProxyBuilder> Builders;

	static HintProxyFabric()
	{
		Builders = new List<HintProxyBuilder>();
		Builders.Add(new HintProxyBuilder((Control? c) => c is ComboBox, (Control c) => new ComboBoxHintProxy((ComboBox)c)));
		Builders.Add(new HintProxyBuilder((Control? c) => c is TextBox, (Control c) => new TextBoxHintProxy((TextBox)c)));
		Builders.Add(new HintProxyBuilder((Control? c) => c is RichTextBox, (Control c) => new RichTextBoxHintProxy((RichTextBox)c)));
		Builders.Add(new HintProxyBuilder((Control? c) => c is PasswordBox, (Control c) => new PasswordBoxHintProxy((PasswordBox)c)));
	}

	public static void RegisterBuilder(Func<Control?, bool> canBuild, Func<Control, IHintProxy> build)
	{
		Builders.Add(new HintProxyBuilder(canBuild, build));
	}

	public static IHintProxy? Get(Control? control)
	{
		if (control == null)
		{
			return null;
		}
		return Builders.FirstOrDefault((HintProxyBuilder v) => v.CanBuild(control))?.Build(control);
	}
}
