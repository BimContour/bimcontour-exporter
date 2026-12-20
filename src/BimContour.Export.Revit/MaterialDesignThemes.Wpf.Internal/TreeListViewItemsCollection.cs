using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;

namespace MaterialDesignThemes.Wpf.Internal;

internal class TreeListViewItemsCollection : ObservableCollection<object?>
{
	private List<int> ItemLevels { get; } = new List<int>();

	private List<bool> ItemIsExpanded { get; } = new List<bool>();

	public TreeListViewItemsCollection(object? wrappedSource)
	{
		if (wrappedSource is IEnumerable enumerable)
		{
			foreach (object item in enumerable)
			{
				Add(item);
			}
		}
		if (wrappedSource is INotifyCollectionChanged source)
		{
			CollectionChangedEventManager.AddHandler(source, ItemsSource_CollectionChanged);
		}
	}

	private int GetPriorNonRootLevelItemsCount(int index, int startingIndex = 0)
	{
		if (index == 0)
		{
			return 0;
		}
		int num = 0;
		int num2 = 0;
		for (int i = startingIndex; i < ItemLevels.Count; i++)
		{
			if (ItemLevels[i] == 0)
			{
				num++;
			}
			else
			{
				num2++;
			}
			if (num > index)
			{
				break;
			}
		}
		return num2;
	}

	public int GetLevel(int index)
	{
		return ItemLevels[index];
	}

	public bool GetIsExpanded(int index)
	{
		return ItemIsExpanded[index];
	}

	public void SetIsExpanded(int index, bool isExpanded)
	{
		ItemIsExpanded[index] = isExpanded;
	}

	public void InsertWithLevel(int index, object? item, int level)
	{
		if (level < 0)
		{
			throw new ArgumentOutOfRangeException("level", level, "Item level must not be negative");
		}
		int num = ((index > 0) ? ItemLevels[index - 1] : (-1));
		if (level > num + 1)
		{
			throw new ArgumentOutOfRangeException("level", level, $"Item level must not be more than one level greater the previous item ({num})");
		}
		int num2 = ((index < Count) ? ItemLevels[index] : 0);
		if (level < num2)
		{
			throw new ArgumentOutOfRangeException("level", level, $"Item level must not be less than the level item after it ({num2})");
		}
		InternalInsertItem(index, item, level);
		if (num >= 0 && num == level - 1)
		{
			ItemIsExpanded[index - 1] = true;
		}
	}

	public object? GetParent(int index)
	{
		if (index < 0 || index >= Count)
		{
			throw new ArgumentOutOfRangeException("index");
		}
		int num = ItemLevels[index];
		if (num == 0)
		{
			return null;
		}
		for (int num2 = index - 1; num2 >= 0; num2--)
		{
			if (ItemLevels[num2] == num - 1)
			{
				return base[num2];
			}
		}
		return null;
	}

	public IEnumerable<int> GetDirectChildrenIndexes(int index)
	{
		if (index < 0 || index >= Count)
		{
			throw new ArgumentOutOfRangeException("index");
		}
		return GetDirectChildrenIndexesImplementation(index);
		IEnumerable<int> GetDirectChildrenIndexesImplementation(int num)
		{
			int parentLevel = ItemLevels[num];
			for (int i = num + 1; i < ItemLevels.Count; i++)
			{
				int level = ItemLevels[i];
				if (level == parentLevel + 1)
				{
					yield return i;
				}
				if (level <= parentLevel)
				{
					break;
				}
			}
		}
	}

	protected override void RemoveItem(int index)
	{
		int priorNonRootLevelItemsCount = GetPriorNonRootLevelItemsCount(index);
		int index2 = index + priorNonRootLevelItemsCount;
		RemoveOffsetAdjustedItem(index2);
	}

	internal void RemoveOffsetAdjustedItem(int index)
	{
		int num = ItemLevels[index];
		InternalRemoveItem(index);
		while (index < Count && ItemLevels[index] > num)
		{
			InternalRemoveItem(index);
		}
	}

	internal void RemoveChildrenOfOffsetAdjustedItem(int index)
	{
		int num = ItemLevels[index];
		if (index + 1 < Count && ItemLevels[index + 1] >= num + 1)
		{
			ItemIsExpanded[index] = false;
			index++;
			InternalRemoveItem(index);
			while (index < Count && ItemLevels[index] > num)
			{
				InternalRemoveItem(index);
			}
		}
	}

	protected override void InsertItem(int index, object? item)
	{
		int priorNonRootLevelItemsCount = GetPriorNonRootLevelItemsCount(index);
		index += priorNonRootLevelItemsCount;
		InternalInsertItem(index, item, 0);
	}

	protected override void MoveItem(int oldIndex, int newIndex)
	{
		MoveOffsetAdjustedItem(oldIndex, newIndex);
	}

	internal void MoveOffsetAdjustedItem(int oldIndex, int newIndex)
	{
		int num = ItemLevels[oldIndex];
		int num2 = oldIndex + 1;
		int num3 = 0;
		while (num2 < Count && ItemLevels[num2] > num)
		{
			num2++;
			num3++;
		}
		int num4 = ItemLevels[newIndex];
		int i;
		for (i = newIndex; i + 1 < Count && ItemLevels[i + 1] > num4; i++)
		{
		}
		if (oldIndex < newIndex)
		{
			int oldIndex2 = oldIndex + 1;
			for (int j = 0; j < num3; j++)
			{
				InternalMoveItem(oldIndex2, i);
			}
			InternalMoveItem(oldIndex, i - num3);
			return;
		}
		InternalMoveItem(oldIndex, newIndex);
		for (int k = 0; k < num3; k++)
		{
			int oldIndex3 = oldIndex + 1 + k;
			int newIndex2 = newIndex + 1 + k;
			InternalMoveItem(oldIndex3, newIndex2);
		}
	}

	private void InternalInsertItem(int index, object? item, int level)
	{
		ItemIsExpanded.Insert(index, item: false);
		ItemLevels.Insert(index, level);
		base.InsertItem(index, item);
	}

	private void InternalRemoveItem(int index)
	{
		ItemIsExpanded.RemoveAt(index);
		ItemLevels.RemoveAt(index);
		base.RemoveItem(index);
	}

	private void InternalMoveItem(int oldIndex, int newIndex)
	{
		ItemIsExpanded.MoveItem(oldIndex, newIndex);
		ItemLevels.MoveItem(oldIndex, newIndex);
		base.MoveItem(oldIndex, newIndex);
	}

	internal void ReplaceOffsetAdjustedItem(int index, object? item)
	{
		int level = GetLevel(index);
		RemoveChildrenOfOffsetAdjustedItem(index);
		RemoveOffsetAdjustedItem(index);
		InsertWithLevel(index, item, level);
	}

	private void ItemsSource_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
	{
		switch (e.Action)
		{
		case NotifyCollectionChangedAction.Add:
		{
			for (int i = 0; i < e.NewItems?.Count; i++)
			{
				Insert(e.NewStartingIndex + i, e.NewItems[i]);
			}
			break;
		}
		case NotifyCollectionChangedAction.Remove:
		{
			for (int l = 0; l < e.OldItems?.Count; l++)
			{
				RemoveAt(e.OldStartingIndex + l);
			}
			break;
		}
		case NotifyCollectionChangedAction.Replace:
		{
			for (int j = 0; j < e.NewItems?.Count; j++)
			{
				int num = GetAbsoluteIndex(e.NewStartingIndex + j);
				if (num >= 0)
				{
					ReplaceOffsetAdjustedItem(num, e.NewItems[j]);
				}
			}
			break;
		}
		case NotifyCollectionChangedAction.Move:
		{
			for (int k = 0; k < e.NewItems?.Count; k++)
			{
				int num2 = GetAbsoluteIndex(e.OldStartingIndex + k);
				int num3 = GetAbsoluteIndex(e.NewStartingIndex + k);
				if (num2 >= 0 && num3 >= 0)
				{
					Move(num2, num3);
				}
			}
			break;
		}
		case NotifyCollectionChangedAction.Reset:
			Clear();
			ItemLevels.Clear();
			{
				foreach (object item in (sender as IEnumerable) ?? Enumerable.Empty<object>())
				{
					Add(item);
				}
				break;
			}
		}
		int GetAbsoluteIndex(int relativeIndex)
		{
			for (int m = 0; m < ItemLevels.Count; m++)
			{
				if (ItemLevels[m] == 0)
				{
					relativeIndex--;
				}
				if (relativeIndex < 0)
				{
					return m;
				}
			}
			return -1;
		}
	}
}
