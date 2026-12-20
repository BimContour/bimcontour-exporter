using System;
using System.ComponentModel;
using System.Globalization;
using System.Media;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Microsoft.Xaml.Behaviors;

namespace ControlzEx.Behaviors;

internal class TextBoxInputMaskBehavior : Behavior<TextBox>
{
	private PropertyChangeNotifier textPropertyNotifier;

	public static readonly DependencyProperty InputMaskProperty = DependencyProperty.Register("InputMask", typeof(string), typeof(TextBoxInputMaskBehavior), new PropertyMetadata(string.Empty));

	public static readonly DependencyProperty PromptCharProperty = DependencyProperty.Register("PromptChar", typeof(char), typeof(TextBoxInputMaskBehavior), new PropertyMetadata('_'));

	public static readonly DependencyProperty ResetOnSpaceProperty = DependencyProperty.Register("ResetOnSpace", typeof(bool), typeof(TextBoxInputMaskBehavior), new PropertyMetadata(false));

	public static readonly DependencyProperty IgnoreSpaceProperty = DependencyProperty.Register("IgnoreSpace", typeof(bool), typeof(TextBoxInputMaskBehavior), new PropertyMetadata(true));

	public string InputMask
	{
		get
		{
			return (string)GetValue(InputMaskProperty);
		}
		set
		{
			SetValue(InputMaskProperty, value);
		}
	}

	public char PromptChar
	{
		get
		{
			return (char)GetValue(PromptCharProperty);
		}
		set
		{
			SetValue(PromptCharProperty, value);
		}
	}

	public bool ResetOnSpace
	{
		get
		{
			return (bool)GetValue(ResetOnSpaceProperty);
		}
		set
		{
			SetValue(ResetOnSpaceProperty, value);
		}
	}

	public bool IgnoreSpace
	{
		get
		{
			return (bool)GetValue(IgnoreSpaceProperty);
		}
		set
		{
			SetValue(IgnoreSpaceProperty, value);
		}
	}

	public MaskedTextProvider Provider { get; private set; }

	protected override void OnAttached()
	{
		base.OnAttached();
		AssociatedObject.Loaded += AssociatedObjectLoaded;
		AssociatedObject.PreviewTextInput += AssociatedObjectPreviewTextInput;
		AssociatedObject.PreviewKeyDown += AssociatedObjectPreviewKeyDown;
		DataObject.AddPastingHandler(AssociatedObject, Pasting);
	}

	protected override void OnDetaching()
	{
		AssociatedObject.Loaded -= AssociatedObjectLoaded;
		AssociatedObject.PreviewTextInput -= AssociatedObjectPreviewTextInput;
		AssociatedObject.PreviewKeyDown -= AssociatedObjectPreviewKeyDown;
		DataObject.RemovePastingHandler(AssociatedObject, Pasting);
		textPropertyNotifier?.Dispose();
		base.OnDetaching();
	}

	private void AssociatedObjectLoaded(object sender, RoutedEventArgs e)
	{
		if (!string.IsNullOrEmpty(InputMask))
		{
			Provider = new MaskedTextProvider(InputMask, CultureInfo.CurrentCulture);
			Provider.PromptChar = PromptChar;
			Provider.SkipLiterals = true;
			Provider.ResetOnSpace = ResetOnSpace;
			Provider.Set(HandleCharacterCasing(AssociatedObject.Text));
			AssociatedObject.AllowDrop = false;
			AssociatedObject.Text = GetProviderText();
			textPropertyNotifier = new PropertyChangeNotifier(AssociatedObject, TextBox.TextProperty);
			textPropertyNotifier.ValueChanged += UpdateText;
		}
	}

	private void AssociatedObjectPreviewTextInput(object sender, TextCompositionEventArgs e)
	{
		if (Provider == null)
		{
			return;
		}
		Debug("PreviewTextInput");
		e.Handled = true;
		string input = HandleCharacterCasing(e.Text);
		TreatSelectedText();
		int nextCharacterPosition = GetNextCharacterPosition(AssociatedObject.CaretIndex);
		if (Keyboard.IsKeyToggled(Key.Insert))
		{
			if (!Provider.Replace(input, nextCharacterPosition))
			{
				SystemSounds.Beep.Play();
				return;
			}
		}
		else if (!Provider.InsertAt(input, nextCharacterPosition))
		{
			SystemSounds.Beep.Play();
			return;
		}
		int nextCharacterPosition2 = GetNextCharacterPosition(nextCharacterPosition + 1);
		RefreshText(nextCharacterPosition2);
	}

	private void AssociatedObjectPreviewKeyDown(object sender, KeyEventArgs e)
	{
		if (Provider == null)
		{
			return;
		}
		Debug("PreviewKeyDown");
		if (e.Key == Key.Space)
		{
			e.Handled = true;
			if (IgnoreSpace)
			{
				SystemSounds.Beep.Play();
				return;
			}
			TreatSelectedText();
			int nextCharacterPosition = GetNextCharacterPosition(AssociatedObject.CaretIndex);
			if (!Provider.InsertAt(" ", nextCharacterPosition))
			{
				SystemSounds.Beep.Play();
				return;
			}
			RefreshText(AssociatedObject.CaretIndex + 1);
		}
		if (e.Key == Key.Back)
		{
			e.Handled = true;
			if (TreatSelectedText())
			{
				RefreshText(AssociatedObject.CaretIndex);
				return;
			}
			if (AssociatedObject.CaretIndex == 0)
			{
				return;
			}
			int position = AssociatedObject.CaretIndex - 1;
			if (Provider.IsEditPosition(position) && !Provider.RemoveAt(position))
			{
				SystemSounds.Beep.Play();
				return;
			}
			RefreshText(AssociatedObject.CaretIndex - 1);
		}
		if (e.Key != Key.Delete)
		{
			return;
		}
		e.Handled = true;
		if (TreatSelectedText())
		{
			RefreshText(AssociatedObject.CaretIndex);
			return;
		}
		int caretIndex = AssociatedObject.CaretIndex;
		if (Provider.IsEditPosition(caretIndex))
		{
			if (!Provider.RemoveAt(caretIndex))
			{
				SystemSounds.Beep.Play();
			}
			else
			{
				RefreshText(AssociatedObject.CaretIndex);
			}
		}
		else
		{
			SystemSounds.Beep.Play();
		}
	}

	private void Pasting(object sender, DataObjectPastingEventArgs e)
	{
		if (Provider == null)
		{
			return;
		}
		if (e.DataObject.GetDataPresent(typeof(string)) && !e.IsDragDrop)
		{
			string input = HandleCharacterCasing((string)e.DataObject.GetData(typeof(string)));
			TreatSelectedText();
			int nextCharacterPosition = GetNextCharacterPosition(AssociatedObject.CaretIndex);
			if (!Provider.InsertAt(input, nextCharacterPosition))
			{
				SystemSounds.Beep.Play();
			}
			else
			{
				RefreshText(nextCharacterPosition);
				AssociatedObject.Focus();
			}
		}
		e.CancelCommand();
	}

	private void UpdateText(object sender, EventArgs eventArgs)
	{
		Debug("UpdateText");
		if (!HandleCharacterCasing(Provider.ToDisplayString()).Equals(HandleCharacterCasing(AssociatedObject.Text)))
		{
			bool flag = Provider.Set(HandleCharacterCasing(AssociatedObject.Text));
			SetText(flag ? GetProviderText() : HandleCharacterCasing(AssociatedObject.Text));
		}
	}

	private string HandleCharacterCasing(string text)
	{
		return AssociatedObject.CharacterCasing switch
		{
			CharacterCasing.Lower => text.ToLower(), 
			CharacterCasing.Upper => text.ToUpper(), 
			_ => text, 
		};
	}

	private bool TreatSelectedText()
	{
		if (AssociatedObject.SelectionLength > 0)
		{
			Provider.RemoveAt(AssociatedObject.SelectionStart, AssociatedObject.SelectionStart + AssociatedObject.SelectionLength - 1);
			return true;
		}
		return false;
	}

	private void RefreshText(int position)
	{
		SetText(GetProviderText());
		Debug("SetText");
		AssociatedObject.CaretIndex = position;
	}

	private void SetText(string text)
	{
		AssociatedObject.Text = (string.IsNullOrWhiteSpace(text) ? string.Empty : text);
	}

	private int GetNextCharacterPosition(int caretIndex)
	{
		int num = caretIndex + GetAnzahlIncludeLiterals(caretIndex);
		int num2 = Provider.FindEditPositionFrom(num, direction: true);
		if (num2 == -1)
		{
			return num;
		}
		return num2;
	}

	private string GetProviderText()
	{
		if (Provider.AssignedEditPositionCount <= 0)
		{
			return HandleCharacterCasing(Provider.ToString(includePrompt: true, includeLiterals: true));
		}
		return HandleCharacterCasing(Provider.ToDisplayString());
	}

	private int GetAnzahlIncludeLiterals(int index)
	{
		return 0;
	}

	private void Debug(string name)
	{
	}
}
