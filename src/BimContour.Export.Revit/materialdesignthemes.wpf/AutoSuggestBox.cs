using System.Collections;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;

namespace MaterialDesignThemes.Wpf;

[TemplatePart(Name = "PART_AutoSuggestBoxList", Type = typeof(ListBox))]
internal class AutoSuggestBox : TextBox
{
	private const string AutoSuggestBoxListPart = "PART_AutoSuggestBoxList";

	protected ListBox? _autoSuggestBoxList;

	public static readonly DependencyProperty SuggestionsProperty;

	public static readonly DependencyProperty ValueMemberProperty;

	public static readonly DependencyProperty DisplayMemberProperty;

	public static readonly DependencyProperty DropDownBackgroundProperty;

	public static readonly DependencyProperty ItemTemplateProperty;

	public static readonly DependencyProperty ItemContainerStyleProperty;

	public static readonly DependencyProperty DropDownElevationProperty;

	public static readonly DependencyProperty DropDownMaxHeightProperty;

	public static readonly DependencyProperty IsSuggestionOpenProperty;

	public static readonly DependencyProperty SelectedItemProperty;

	public static readonly DependencyProperty SelectedValueProperty;

	public static readonly RoutedEvent SuggestionChosenEvent;

	public IEnumerable Suggestions
	{
		get
		{
			return (IEnumerable)GetValue(SuggestionsProperty);
		}
		set
		{
			SetValue(SuggestionsProperty, value);
		}
	}

	public string ValueMember
	{
		get
		{
			return (string)GetValue(ValueMemberProperty);
		}
		set
		{
			SetValue(ValueMemberProperty, value);
		}
	}

	public string DisplayMember
	{
		get
		{
			return (string)GetValue(DisplayMemberProperty);
		}
		set
		{
			SetValue(DisplayMemberProperty, value);
		}
	}

	public Brush DropDownBackground
	{
		get
		{
			return (Brush)GetValue(DropDownBackgroundProperty);
		}
		set
		{
			SetValue(DropDownBackgroundProperty, value);
		}
	}

	public DataTemplate ItemTemplate
	{
		get
		{
			return (DataTemplate)GetValue(ItemTemplateProperty);
		}
		set
		{
			SetValue(ItemTemplateProperty, value);
		}
	}

	public Style ItemContainerStyle
	{
		get
		{
			return (Style)GetValue(ItemContainerStyleProperty);
		}
		set
		{
			SetValue(ItemContainerStyleProperty, value);
		}
	}

	public Elevation DropDownElevation
	{
		get
		{
			return (Elevation)GetValue(DropDownElevationProperty);
		}
		set
		{
			SetValue(DropDownElevationProperty, value);
		}
	}

	public double DropDownMaxHeight
	{
		get
		{
			return (double)GetValue(DropDownMaxHeightProperty);
		}
		set
		{
			SetValue(DropDownMaxHeightProperty, value);
		}
	}

	public bool IsSuggestionOpen
	{
		get
		{
			return (bool)GetValue(IsSuggestionOpenProperty);
		}
		set
		{
			SetValue(IsSuggestionOpenProperty, value);
		}
	}

	public object SelectedItem
	{
		get
		{
			return GetValue(SelectedItemProperty);
		}
		set
		{
			SetValue(SelectedItemProperty, value);
		}
	}

	public object SelectedValue
	{
		get
		{
			return GetValue(SelectedValueProperty);
		}
		set
		{
			SetValue(SelectedValueProperty, value);
		}
	}

	public event RoutedPropertyChangedEventHandler<object> SuggestionChosen
	{
		add
		{
			AddHandler(SuggestionChosenEvent, value);
		}
		remove
		{
			RemoveHandler(SuggestionChosenEvent, value);
		}
	}

	static AutoSuggestBox()
	{
		SuggestionsProperty = DependencyProperty.Register("Suggestions", typeof(IEnumerable), typeof(AutoSuggestBox), new PropertyMetadata(null));
		ValueMemberProperty = DependencyProperty.Register("ValueMember", typeof(string), typeof(AutoSuggestBox), new PropertyMetadata((object)null));
		DisplayMemberProperty = DependencyProperty.Register("DisplayMember", typeof(string), typeof(AutoSuggestBox), new PropertyMetadata((object)null));
		DropDownBackgroundProperty = DependencyProperty.Register("DropDownBackground", typeof(Brush), typeof(AutoSuggestBox), new PropertyMetadata((object)null));
		ItemTemplateProperty = DependencyProperty.Register("ItemTemplate", typeof(DataTemplate), typeof(AutoSuggestBox), new PropertyMetadata((object)null));
		ItemContainerStyleProperty = DependencyProperty.Register("ItemContainerStyle", typeof(Style), typeof(AutoSuggestBox), new PropertyMetadata((object)null));
		DropDownElevationProperty = DependencyProperty.Register("DropDownElevation", typeof(Elevation), typeof(AutoSuggestBox), new PropertyMetadata(Elevation.Dp0));
		DropDownMaxHeightProperty = DependencyProperty.Register("DropDownMaxHeight", typeof(double), typeof(AutoSuggestBox), new PropertyMetadata(200.0));
		IsSuggestionOpenProperty = DependencyProperty.Register("IsSuggestionOpen", typeof(bool), typeof(AutoSuggestBox), new PropertyMetadata(false));
		SelectedItemProperty = DependencyProperty.Register("SelectedItem", typeof(object), typeof(AutoSuggestBox), new PropertyMetadata((object)null));
		SelectedValueProperty = DependencyProperty.Register("SelectedValue", typeof(object), typeof(AutoSuggestBox), new PropertyMetadata((object)null));
		SuggestionChosenEvent = EventManager.RegisterRoutedEvent("SuggestionChosen", RoutingStrategy.Bubble, typeof(RoutedPropertyChangedEventHandler<object>), typeof(AutoSuggestBox));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(AutoSuggestBox), new FrameworkPropertyMetadata(typeof(AutoSuggestBox)));
	}

	public override void OnApplyTemplate()
	{
		if (_autoSuggestBoxList != null)
		{
			_autoSuggestBoxList.PreviewMouseDown -= AutoSuggestionListBox_PreviewMouseDown;
		}
		if (GetTemplateChild("PART_AutoSuggestBoxList") is ListBox listBox)
		{
			_autoSuggestBoxList = listBox;
			base.OnApplyTemplate();
			listBox.PreviewMouseDown += AutoSuggestionListBox_PreviewMouseDown;
		}
	}

	protected override void OnPreviewKeyDown(KeyEventArgs e)
	{
		base.OnPreviewKeyDown(e);
		if (_autoSuggestBoxList != null)
		{
			switch (e.Key)
			{
			default:
				return;
			case Key.Down:
				IncrementSelection();
				break;
			case Key.Up:
				DecrementSelection();
				break;
			case Key.Return:
				CommitValueSelection();
				break;
			case Key.Escape:
				CloseAutoSuggestionPopUp();
				break;
			case Key.Tab:
				CommitValueSelection();
				break;
			}
			e.Handled = true;
		}
	}

	protected override void OnLostFocus(RoutedEventArgs e)
	{
		base.OnLostFocus(e);
		CloseAutoSuggestionPopUp();
	}

	protected override void OnTextChanged(TextChangedEventArgs e)
	{
		base.OnTextChanged(e);
		if (_autoSuggestBoxList != null)
		{
			if ((Text.Length == 0 || _autoSuggestBoxList.Items.Count == 0) && IsSuggestionOpen)
			{
				IsSuggestionOpen = false;
			}
			else if (Text.Length > 0 && !IsSuggestionOpen && IsFocused && _autoSuggestBoxList.Items.Count > 0)
			{
				IsSuggestionOpen = true;
			}
		}
	}

	private void AutoSuggestionListBox_PreviewMouseDown(object sender, MouseButtonEventArgs e)
	{
		if (_autoSuggestBoxList != null && e.OriginalSource is FrameworkElement { DataContext: var dataContext } && _autoSuggestBoxList.Items.Contains(dataContext))
		{
			if (_autoSuggestBoxList.SelectedItem != dataContext)
			{
				_autoSuggestBoxList.SelectionChanged += OnSelectionChanged;
				_autoSuggestBoxList.SelectedItem = dataContext;
			}
			else
			{
				_autoSuggestBoxList.SelectedItem = dataContext;
				CommitValueSelection();
			}
			e.Handled = true;
		}
		void OnSelectionChanged(object obj, SelectionChangedEventArgs e2)
		{
			_autoSuggestBoxList.SelectionChanged -= OnSelectionChanged;
			CommitValueSelection();
		}
	}

	private void CloseAutoSuggestionPopUp()
	{
		IsSuggestionOpen = false;
	}

	private void CommitValueSelection()
	{
		CommitValueSelection(_autoSuggestBoxList?.SelectedValue);
	}

	private void CommitValueSelection(object? selectedValue)
	{
		string text = Text;
		Text = selectedValue?.ToString();
		if (Text != null)
		{
			CaretIndex = Text.Length;
		}
		CloseAutoSuggestionPopUp();
		RoutedPropertyChangedEventArgs<object> e = new RoutedPropertyChangedEventArgs<object>(text, Text)
		{
			RoutedEvent = SuggestionChosenEvent
		};
		RaiseEvent(e);
	}

	private void DecrementSelection()
	{
		if (_autoSuggestBoxList != null)
		{
			ICollectionView defaultView = CollectionViewSource.GetDefaultView(Suggestions);
			if (defaultView.IsCurrentBeforeFirst)
			{
				defaultView.MoveCurrentToLast();
			}
			else
			{
				defaultView.MoveCurrentToPrevious();
			}
			_autoSuggestBoxList.ScrollIntoView(_autoSuggestBoxList.SelectedItem);
		}
	}

	private void IncrementSelection()
	{
		if (_autoSuggestBoxList != null)
		{
			ICollectionView defaultView = CollectionViewSource.GetDefaultView(Suggestions);
			if (defaultView.IsCurrentAfterLast)
			{
				defaultView.MoveCurrentToFirst();
			}
			else
			{
				defaultView.MoveCurrentToNext();
			}
			_autoSuggestBoxList.ScrollIntoView(_autoSuggestBoxList.SelectedItem);
		}
	}
}
