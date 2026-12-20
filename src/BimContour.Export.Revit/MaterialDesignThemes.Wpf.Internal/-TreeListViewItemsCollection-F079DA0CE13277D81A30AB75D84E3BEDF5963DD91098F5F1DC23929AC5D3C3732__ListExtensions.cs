using System.Collections;

namespace MaterialDesignThemes.Wpf.Internal;

internal static class _003CTreeListViewItemsCollection_003EF079DA0CE13277D81A30AB75D84E3BEDF5963DD91098F5F1DC23929AC5D3C3732__ListExtensions
{
	public static void MoveItem(this IList list, int oldIndex, int newIndex)
	{
		if (oldIndex != newIndex)
		{
			object value = list[oldIndex];
			list.RemoveAt(oldIndex);
			list.Insert(newIndex, value);
		}
	}
}
