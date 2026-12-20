using System.Windows;
using System.Windows.Shapes;
using Microsoft.Xaml.Behaviors;

namespace MahApps.Metro.Behaviors;

internal class BindableResourceBehavior : Behavior<Shape>
{
	public static readonly DependencyProperty ResourceNameProperty = DependencyProperty.Register("ResourceName", typeof(string), typeof(BindableResourceBehavior), new PropertyMetadata((object)null));

	public static readonly DependencyProperty PropertyProperty = DependencyProperty.Register("Property", typeof(DependencyProperty), typeof(BindableResourceBehavior), new PropertyMetadata((object)null));

	public string ResourceName
	{
		get
		{
			return (string)GetValue(ResourceNameProperty);
		}
		set
		{
			SetValue(ResourceNameProperty, value);
		}
	}

	public DependencyProperty Property
	{
		get
		{
			return (DependencyProperty)GetValue(PropertyProperty);
		}
		set
		{
			SetValue(PropertyProperty, value);
		}
	}

	protected override void OnAttached()
	{
		AssociatedObject.SetResourceReference(Property, ResourceName);
		base.OnAttached();
	}
}
