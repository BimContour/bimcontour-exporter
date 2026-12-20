using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Data;
using System.Windows.Markup;

namespace BimContour.Export.Revit.Localization;

[ContentProperty("ArgumentBindings")]
public class LocalizationExtension : MarkupExtension
{
	private Collection<BindingBase> _arguments;

	public string Key { get; set; }

	public Binding KeyBinding { get; set; }

	public IEnumerable<object> Arguments { get; set; }

	public Collection<BindingBase> ArgumentBindings
	{
		get
		{
			return _arguments ?? (_arguments = new Collection<BindingBase>());
		}
		set
		{
			_arguments = value;
		}
	}

	public LocalizationExtension()
	{
	}

	public LocalizationExtension(string key)
	{
		Key = key;
	}

	public override object ProvideValue(IServiceProvider serviceProvider)
	{
		if (Key != null && KeyBinding != null)
		{
			throw new ArgumentException("Нельзя одновременно задать Key и KeyBinding");
		}
		if (Key == null && KeyBinding == null)
		{
			throw new ArgumentException("Необходимо задать Key или KeyBinding");
		}
		if (Arguments != null && ArgumentBindings.Any())
		{
			throw new ArgumentException("Нельзя одновременно задать Arguments и ArgumentBindings");
		}
		IProvideValueTarget provideValueTarget = (IProvideValueTarget)serviceProvider.GetService(typeof(IProvideValueTarget));
		if (provideValueTarget.TargetObject.GetType().FullName == "System.Windows.SharedDp")
		{
			return this;
		}
		if (KeyBinding != null || ArgumentBindings.Any())
		{
			BindingLocalizationListener bindingLocalizationListener = new BindingLocalizationListener();
			Binding item = new Binding
			{
				Source = bindingLocalizationListener
			};
			Binding item2 = KeyBinding ?? new Binding
			{
				Source = Key
			};
			MultiBinding multiBinding = new MultiBinding
			{
				Converter = new BindingLocalizationConverter(),
				ConverterParameter = Arguments,
				Bindings = 
				{
					(BindingBase)item,
					(BindingBase)item2
				}
			};
			foreach (BindingBase argumentBinding in ArgumentBindings)
			{
				multiBinding.Bindings.Add(argumentBinding);
			}
			object obj = multiBinding.ProvideValue(serviceProvider);
			bindingLocalizationListener.SetBinding(obj as BindingExpressionBase);
			return obj;
		}
		if (!string.IsNullOrEmpty(Key))
		{
			KeyLocalizationListener keyLocalizationListener = new KeyLocalizationListener(Key, Arguments?.ToArray());
			if ((provideValueTarget.TargetObject is DependencyObject && provideValueTarget.TargetProperty is DependencyProperty) || provideValueTarget.TargetObject is Setter)
			{
				return new Binding("Value")
				{
					Source = keyLocalizationListener,
					UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged
				}.ProvideValue(serviceProvider);
			}
			if (provideValueTarget.TargetObject is Binding binding && provideValueTarget.TargetProperty != null && provideValueTarget.TargetProperty.GetType().FullName == "System.Reflection.RuntimePropertyInfo")
			{
				binding.Path = new PropertyPath("Value");
				binding.UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged;
				return keyLocalizationListener;
			}
			return keyLocalizationListener.Value;
		}
		return null;
	}
}
