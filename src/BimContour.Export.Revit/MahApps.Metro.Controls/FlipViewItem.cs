using System.Windows;
using System.Windows.Controls;

namespace MahApps.Metro.Controls;

internal class FlipViewItem : ContentControl
{
	public static readonly DependencyProperty BannerTextProperty;

	private static readonly DependencyPropertyKey OwnerPropertyKey;

	public static readonly DependencyProperty OwnerProperty;

	public object BannerText
	{
		get
		{
			return GetValue(BannerTextProperty);
		}
		set
		{
			SetValue(BannerTextProperty, value);
		}
	}

	public FlipView Owner
	{
		get
		{
			return (FlipView)GetValue(OwnerProperty);
		}
		protected set
		{
			SetValue(OwnerPropertyKey, value);
		}
	}

	static FlipViewItem()
	{
		BannerTextProperty = DependencyProperty.Register("BannerText", typeof(object), typeof(FlipViewItem), new FrameworkPropertyMetadata("Banner", FrameworkPropertyMetadataOptions.AffectsRender, (DependencyObject d, DependencyPropertyChangedEventArgs e) =>
		{
			((FlipViewItem)d).ExecuteWhenLoaded(() =>
			{
				((FlipViewItem)d).Owner?.SetCurrentValue(FlipView.BannerTextProperty, e.NewValue);
			});
		}));
		OwnerPropertyKey = DependencyProperty.RegisterReadOnly("Owner", typeof(FlipView), typeof(FlipViewItem), new PropertyMetadata(null));
		OwnerProperty = OwnerPropertyKey.DependencyProperty;
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(FlipViewItem), new FrameworkPropertyMetadata(typeof(FlipViewItem)));
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		FlipView value = ItemsControl.ItemsControlFromItemContainer(this) as FlipView;
		SetValue(OwnerPropertyKey, value);
	}
}
