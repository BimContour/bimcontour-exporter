using System;
using System.Windows;

namespace Microsoft.Xaml.Behaviors;

internal class TriggerActionCollection : AttachableCollection<TriggerAction>
{
	internal TriggerActionCollection()
	{
	}

	protected override void OnAttached()
	{
		using Enumerator enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			enumerator.Current.Attach(AssociatedObject);
		}
	}

	protected override void OnDetaching()
	{
		using Enumerator enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			enumerator.Current.Detach();
		}
	}

	internal override void ItemAdded(TriggerAction item)
	{
		if (item.IsHosted)
		{
			throw new InvalidOperationException(ExceptionStringTable.CannotHostTriggerActionMultipleTimesExceptionMessage);
		}
		if (AssociatedObject != null)
		{
			item.Attach(AssociatedObject);
		}
		item.IsHosted = true;
	}

	internal override void ItemRemoved(TriggerAction item)
	{
		if (((IAttachedObject)item).AssociatedObject != null)
		{
			item.Detach();
		}
		item.IsHosted = false;
	}

	protected override Freezable CreateInstanceCore()
	{
		return new TriggerActionCollection();
	}
}
