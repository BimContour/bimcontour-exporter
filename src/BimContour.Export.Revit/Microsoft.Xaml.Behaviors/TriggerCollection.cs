using System.Windows;

namespace Microsoft.Xaml.Behaviors;

internal sealed class TriggerCollection : AttachableCollection<TriggerBase>
{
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

	internal override void ItemAdded(TriggerBase item)
	{
		if (AssociatedObject != null)
		{
			item.Attach(AssociatedObject);
		}
	}

	internal override void ItemRemoved(TriggerBase item)
	{
		if (((IAttachedObject)item).AssociatedObject != null)
		{
			item.Detach();
		}
	}

	protected override Freezable CreateInstanceCore()
	{
		return new TriggerCollection();
	}
}
