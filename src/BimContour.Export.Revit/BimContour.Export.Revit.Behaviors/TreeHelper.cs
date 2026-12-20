using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace BimContour.Export.Revit.Behaviors;

public static class TreeHelper
{
	public static T TryFindParent<T>(this DependencyObject child) where T : DependencyObject
	{
		DependencyObject parentObject = child.GetParentObject();
		if (parentObject == null)
		{
			return null;
		}
		return (parentObject as T) ?? parentObject.TryFindParent<T>();
	}

	public static IEnumerable<DependencyObject> GetAncestors(this DependencyObject child)
	{
		for (DependencyObject parent = VisualTreeHelper.GetParent(child); parent != null; parent = VisualTreeHelper.GetParent(parent))
		{
			yield return parent;
		}
	}

	public static IEnumerable<DependencyObject> GetVisualAncestry(this DependencyObject? leaf)
	{
		while (leaf != null)
		{
			yield return leaf;
			leaf = ((leaf is Visual || leaf is Visual3D) ? VisualTreeHelper.GetParent(leaf) : LogicalTreeHelper.GetParent(leaf));
		}
	}

	public static T GetVisualAncestor<T>(this DependencyObject? leaf) where T : DependencyObject
	{
		while (leaf != null)
		{
			if (leaf is T result)
			{
				return result;
			}
			leaf = ((leaf is Visual || leaf is Visual3D) ? VisualTreeHelper.GetParent(leaf) : LogicalTreeHelper.GetParent(leaf));
		}
		return null;
	}

	public static T FindChild<T>(this DependencyObject parent, string childName = null) where T : DependencyObject
	{
		if (parent == null)
		{
			return null;
		}
		T val = null;
		int childrenCount = VisualTreeHelper.GetChildrenCount(parent);
		for (int i = 0; i < childrenCount; i++)
		{
			DependencyObject child = VisualTreeHelper.GetChild(parent, i);
			if (child as T == null)
			{
				val = child.FindChild<T>(childName);
				if (val != null)
				{
					break;
				}
				continue;
			}
			if (!string.IsNullOrEmpty(childName))
			{
				if (child is IFrameworkInputElement frameworkInputElement && frameworkInputElement.Name == childName)
				{
					val = (T)child;
					break;
				}
				val = child.FindChild<T>(childName);
				if (val != null)
				{
					break;
				}
				continue;
			}
			val = (T)child;
			break;
		}
		return val;
	}

	public static DependencyObject GetParentObject(this DependencyObject child)
	{
		if (child == null)
		{
			return null;
		}
		if (child is ContentElement contentElement)
		{
			DependencyObject parent = ContentOperations.GetParent(contentElement);
			if (parent != null)
			{
				return parent;
			}
			if (!(contentElement is FrameworkContentElement frameworkContentElement))
			{
				return null;
			}
			return frameworkContentElement.Parent;
		}
		DependencyObject parent2 = VisualTreeHelper.GetParent(child);
		if (parent2 != null)
		{
			return parent2;
		}
		if (child is FrameworkElement { Parent: { } parent3 })
		{
			return parent3;
		}
		return null;
	}

	public static IEnumerable<T> FindChildren<T>(this DependencyObject source, bool forceUsingTheVisualTreeHelper = false) where T : DependencyObject
	{
		if (source == null)
		{
			yield break;
		}
		IEnumerable<DependencyObject> childObjects = source.GetChildObjects(forceUsingTheVisualTreeHelper);
		foreach (DependencyObject child in childObjects)
		{
			if (child != null && child is T)
			{
				yield return (T)child;
			}
			foreach (T item in child.FindChildren<T>(forceUsingTheVisualTreeHelper))
			{
				yield return item;
			}
		}
	}

	public static IEnumerable<DependencyObject> GetChildObjects(this DependencyObject parent, bool forceUsingTheVisualTreeHelper = false)
	{
		if (parent == null)
		{
			yield break;
		}
		if (!forceUsingTheVisualTreeHelper && (parent is ContentElement || parent is FrameworkElement))
		{
			foreach (object child in LogicalTreeHelper.GetChildren(parent))
			{
				if (child is DependencyObject dependencyObject)
				{
					yield return dependencyObject;
				}
			}
		}
		else if (parent is Visual || parent is Visual3D)
		{
			int count = VisualTreeHelper.GetChildrenCount(parent);
			for (int i = 0; i < count; i++)
			{
				yield return VisualTreeHelper.GetChild(parent, i);
			}
		}
	}

	public static T TryFindFromPoint<T>(UIElement reference, Point point) where T : DependencyObject
	{
		if (!(reference.InputHitTest(point) is DependencyObject dependencyObject))
		{
			return null;
		}
		if (dependencyObject is T result)
		{
			return result;
		}
		return dependencyObject.TryFindParent<T>();
	}

	public static bool IsDescendantOf(this DependencyObject node, DependencyObject reference)
	{
		bool result = false;
		DependencyObject dependencyObject = node;
		while (dependencyObject != null)
		{
			if (dependencyObject == reference)
			{
				result = true;
				break;
			}
			if (dependencyObject is Popup popup)
			{
				dependencyObject = popup;
				if (popup != null)
				{
					dependencyObject = popup.Parent;
					if (dependencyObject == null)
					{
						dependencyObject = popup.PlacementTarget;
					}
				}
			}
			else
			{
				dependencyObject = dependencyObject.GetParentObject();
			}
		}
		return result;
	}
}
