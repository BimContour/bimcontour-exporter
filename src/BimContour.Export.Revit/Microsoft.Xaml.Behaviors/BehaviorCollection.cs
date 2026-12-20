using System.Windows;

namespace Microsoft.Xaml.Behaviors;

internal sealed class BehaviorCollection : AttachableCollection<Behavior>
{
	internal BehaviorCollection()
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

	internal override void ItemAdded(Behavior item)
	{
		if (AssociatedObject != null)
		{
			item.Attach(AssociatedObject);
		}
	}

	internal override void ItemRemoved(Behavior item)
	{
		if (((IAttachedObject)item).AssociatedObject != null)
		{
			item.Detach();
		}
	}

	protected override Freezable CreateInstanceCore()
	{
		return new BehaviorCollection();
	}
}
