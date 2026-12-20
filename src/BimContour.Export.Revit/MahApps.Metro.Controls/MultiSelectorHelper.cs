using System;
using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;

namespace MahApps.Metro.Controls;

internal static class MultiSelectorHelper
{
	private class MultiSelectorBinding
	{
		private readonly Selector _selector;

		private readonly IList _collection;

		public MultiSelectorBinding(Selector selector, IList collection)
		{
			_selector = selector;
			_collection = collection;
			if (selector is ListBox listBox)
			{
				listBox.SelectedItems.Clear();
				{
					foreach (object item in collection)
					{
						listBox.SelectedItems.Add(item);
					}
					return;
				}
			}
			if (!(_selector is MultiSelector multiSelector))
			{
				return;
			}
			multiSelector.SelectedItems.Clear();
			foreach (object item2 in collection)
			{
				multiSelector.SelectedItems.Add(item2);
			}
		}

		public void Bind()
		{
			UnBind();
			_selector.SelectionChanged += OnSelectionChanged;
			if (_collection is INotifyCollectionChanged notifyCollectionChanged)
			{
				notifyCollectionChanged.CollectionChanged += OnCollectionChanged;
			}
		}

		public void UnBind()
		{
			_selector.SelectionChanged -= OnSelectionChanged;
			if (_collection is INotifyCollectionChanged notifyCollectionChanged)
			{
				notifyCollectionChanged.CollectionChanged -= OnCollectionChanged;
			}
		}

		private void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			INotifyCollectionChanged notifyCollectionChanged = _collection as INotifyCollectionChanged;
			if (notifyCollectionChanged != null)
			{
				notifyCollectionChanged.CollectionChanged -= OnCollectionChanged;
			}
			try
			{
				foreach (object removedItem in e.RemovedItems)
				{
					_collection.Remove(removedItem);
				}
				foreach (object addedItem in e.AddedItems)
				{
					_collection.Add(addedItem);
				}
			}
			finally
			{
				if (notifyCollectionChanged != null)
				{
					notifyCollectionChanged.CollectionChanged += OnCollectionChanged;
				}
			}
		}

		private void OnCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
		{
			_selector.SelectionChanged -= OnSelectionChanged;
			try
			{
				if (_selector is ListBox listBox)
				{
					switch (e.Action)
					{
					case NotifyCollectionChangedAction.Add:
					{
						foreach (object newItem in e.NewItems)
						{
							listBox.SelectedItems.Add(newItem);
						}
						break;
					}
					case NotifyCollectionChangedAction.Remove:
					{
						foreach (object oldItem in e.OldItems)
						{
							listBox.SelectedItems.Remove(oldItem);
						}
						break;
					}
					case NotifyCollectionChangedAction.Replace:
					case NotifyCollectionChangedAction.Move:
						RemoveItems(listBox.SelectedItems, e);
						AddItems(listBox.SelectedItems, e);
						break;
					case NotifyCollectionChangedAction.Reset:
						listBox.SelectedItems.Clear();
						break;
					}
				}
				else
				{
					if (!(_selector is MultiSelector multiSelector))
					{
						return;
					}
					switch (e.Action)
					{
					case NotifyCollectionChangedAction.Add:
					{
						foreach (object newItem2 in e.NewItems)
						{
							multiSelector.SelectedItems.Add(newItem2);
						}
						break;
					}
					case NotifyCollectionChangedAction.Remove:
					{
						foreach (object oldItem2 in e.OldItems)
						{
							multiSelector.SelectedItems.Remove(oldItem2);
						}
						break;
					}
					case NotifyCollectionChangedAction.Replace:
					case NotifyCollectionChangedAction.Move:
						RemoveItems(multiSelector.SelectedItems, e);
						AddItems(multiSelector.SelectedItems, e);
						break;
					case NotifyCollectionChangedAction.Reset:
						multiSelector.SelectedItems.Clear();
						break;
					}
				}
			}
			finally
			{
				_selector.SelectionChanged += OnSelectionChanged;
			}
		}

		private static void RemoveItems(IList list, NotifyCollectionChangedEventArgs e)
		{
			int count = e.OldItems.Count;
			for (int i = 0; i < count; i++)
			{
				list.RemoveAt(e.OldStartingIndex);
			}
		}

		private static void AddItems(IList list, NotifyCollectionChangedEventArgs e)
		{
			int count = e.NewItems.Count;
			for (int i = 0; i < count; i++)
			{
				int num = e.NewStartingIndex + i;
				if (num > list.Count)
				{
					list.Add(e.NewItems[i]);
				}
				else
				{
					list.Insert(num, e.NewItems[i]);
				}
			}
		}
	}

	public static readonly DependencyProperty SelectedItemsProperty = DependencyProperty.RegisterAttached("SelectedItems", typeof(IList), typeof(MultiSelectorHelper), new FrameworkPropertyMetadata(null, OnSelectedItemsChanged));

	private static readonly DependencyProperty SelectedItemBindingProperty = DependencyProperty.RegisterAttached("SelectedItemBinding", typeof(MultiSelectorBinding), typeof(MultiSelectorHelper));

	private static void OnSelectedItemsChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (!(d is ListBox) && !(d is MultiSelector))
		{
			throw new ArgumentException("The property 'SelectedItems' may only be set on ListBox or MultiSelector elements.");
		}
		if (e.OldValue != e.NewValue)
		{
			GetSelectedItemBinding(d)?.UnBind();
			MultiSelectorBinding multiSelectorBinding = new MultiSelectorBinding((Selector)d, (IList)e.NewValue);
			SetSelectedItemBinding(d, multiSelectorBinding);
			multiSelectorBinding.Bind();
		}
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(ListBox))]
	[AttachedPropertyBrowsableForType(typeof(MultiSelector))]
	public static IList GetSelectedItems(DependencyObject element)
	{
		return (IList)element.GetValue(SelectedItemsProperty);
	}

	[Category("MahApps.Metro")]
	[AttachedPropertyBrowsableForType(typeof(ListBox))]
	[AttachedPropertyBrowsableForType(typeof(MultiSelector))]
	public static void SetSelectedItems(DependencyObject element, IList value)
	{
		element.SetValue(SelectedItemsProperty, value);
	}

	[AttachedPropertyBrowsableForType(typeof(ListBox))]
	[AttachedPropertyBrowsableForType(typeof(MultiSelector))]
	private static MultiSelectorBinding GetSelectedItemBinding(DependencyObject element)
	{
		return (MultiSelectorBinding)element.GetValue(SelectedItemBindingProperty);
	}

	[AttachedPropertyBrowsableForType(typeof(ListBox))]
	[AttachedPropertyBrowsableForType(typeof(MultiSelector))]
	private static void SetSelectedItemBinding(DependencyObject element, MultiSelectorBinding value)
	{
		element.SetValue(SelectedItemBindingProperty, value);
	}
}
